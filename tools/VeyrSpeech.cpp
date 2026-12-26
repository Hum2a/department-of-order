// Local synthesis only. Never selects an endpoint or writes a recording.
#include <windows.h>
#include <sapi.h>
#include <wrl/client.h>
#include <string>
using Microsoft::WRL::ComPtr;

namespace {
struct Apartment {
    HRESULT result = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    ~Apartment() { if (SUCCEEDED(result)) CoUninitialize(); }
};
#define DESKTOP SPCAT_VOICES L"\\Tokens\\TTS_MS_"
#define MODERN L"HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Speech_OneCore\\Voices\\Tokens\\MSTTS_V110_"
// Each profile names a preferred installed voice and an older one to fall back on.
constexpr const wchar_t* voices[][2] = {
    { DESKTOP L"EN-US_DAVID_11.0", MODERN L"enUS_DavidM" },
    { DESKTOP L"EN-GB_HAZEL_11.0", MODERN L"enGB_HazelM" },
    { DESKTOP L"EN-US_ZIRA_11.0", MODERN L"enUS_ZiraM" },
    { MODERN L"enGB_GeorgeM", DESKTOP L"EN-US_DAVID_11.0" },
    { MODERN L"enGB_SusanM", DESKTOP L"EN-GB_HAZEL_11.0" },
    { MODERN L"enUS_MarkM", DESKTOP L"EN-US_DAVID_11.0" }
};
std::wstring Markup(const wchar_t* text, int pitch) {
    std::wstring out = L"<pitch absmiddle=\"" + std::to_wstring(pitch) + L"\">";
    for (; *text; ++text) {
        if (*text == L'&') out += L"&amp;";
        else if (*text == L'<') out += L"&lt;";
        else if (*text == L'>') out += L"&gt;";
        else out += *text;
    }
    return out + L"</pitch>";
}
bool Select(ISpVoice* speaker, const wchar_t* id) {
    ComPtr<ISpObjectToken> token;
    return SUCCEEDED(CoCreateInstance(CLSID_SpObjectToken, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&token))) &&
        SUCCEEDED(token->SetId(nullptr, id, FALSE)) && SUCCEEDED(speaker->SetVoice(token.Get()));
}
}

// Return mono signed 16-bit PCM samples at 22.05 kHz, or zero for subtitle fallback.
// Restrict selection to the listed, locally installed system voices.
extern "C" __declspec(dllexport) int __cdecl ReadVoice(
    int profile, int speed, int pitch, const wchar_t* text, short* result, int capacity)
{
    if (!text || !result || capacity < 1 || capacity > 441000 ||
        wcsnlen_s(text, 181) > 180 || profile < 0 || profile > 5 || speed < -4 || speed > 4 || pitch < -10 || pitch > 10) return 0;
    Apartment apartment;
    if (FAILED(apartment.result) && apartment.result != RPC_E_CHANGED_MODE) return 0;
    ComPtr<ISpVoice> speaker;
    ComPtr<IStream> memory;
    ComPtr<ISpStream> wave;
    if (FAILED(CoCreateInstance(CLSID_SpVoice, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&speaker))) ||
        !(Select(speaker.Get(), voices[profile][0]) || Select(speaker.Get(), voices[profile][1])) || FAILED(speaker->SetRate(speed)) ||
        FAILED(CreateStreamOnHGlobal(nullptr, TRUE, &memory)) ||
        FAILED(CoCreateInstance(CLSID_SpStream, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&wave)))) return 0;

    WAVEFORMATEX format = { WAVE_FORMAT_PCM, 1, 22050, 44100, 2, 16, 0 };
    if (FAILED(wave->SetBaseStream(memory.Get(), SPDFID_WaveFormatEx, &format)) ||
        FAILED(speaker->SetOutput(wave.Get(), FALSE)) ||
        FAILED(speaker->Speak(Markup(text, pitch).c_str(), SPF_IS_XML, nullptr))) return 0;
    STATSTG info{};
    if (FAILED(memory->Stat(&info, STATFLAG_NONAME)) || info.cbSize.QuadPart > 2ULL * capacity ||
        FAILED(memory->Seek({}, STREAM_SEEK_SET, nullptr))) return 0;
    ULONG bytes = 0;
    if (FAILED(memory->Read(result, info.cbSize.LowPart, &bytes)) || bytes != info.cbSize.LowPart) return 0;
    return static_cast<int>(bytes / 2);
}

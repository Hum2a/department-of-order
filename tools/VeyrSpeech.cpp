// Local synthesis only. Never selects an endpoint or writes a recording.
#include <windows.h>
#include <sapi.h>
#include <wrl/client.h>
using Microsoft::WRL::ComPtr;

namespace {
struct Apartment {
    HRESULT result = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    ~Apartment() { if (SUCCEEDED(result)) CoUninitialize(); }
};
constexpr const wchar_t* voices[] = {
    SPCAT_VOICES L"\\Tokens\\TTS_MS_EN-US_DAVID_11.0",
    SPCAT_VOICES L"\\Tokens\\TTS_MS_EN-GB_HAZEL_11.0",
    SPCAT_VOICES L"\\Tokens\\TTS_MS_EN-US_ZIRA_11.0"
};
}

// Return mono signed 16-bit PCM samples at 22.05 kHz, or zero for subtitle fallback.
// Restrict selection to the three supported, locally installed system voices.
extern "C" __declspec(dllexport) int __cdecl ReadBark(
    int profile, int speed, const wchar_t* text, short* result, int capacity)
{
    if (!text || !result || capacity < 1 || capacity > 441000 ||
        wcsnlen_s(text, 181) > 180 || profile < 0 || profile > 2 || speed < -4 || speed > 4) return 0;
    Apartment apartment;
    if (FAILED(apartment.result) && apartment.result != RPC_E_CHANGED_MODE) return 0;
    ComPtr<ISpVoice> speaker;
    ComPtr<ISpObjectToken> token;
    ComPtr<IStream> memory;
    ComPtr<ISpStream> wave;
    if (FAILED(CoCreateInstance(CLSID_SpObjectToken, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&token))) ||
        FAILED(token->SetId(nullptr, voices[profile], FALSE)) ||
        FAILED(CoCreateInstance(CLSID_SpVoice, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&speaker))) ||
        FAILED(speaker->SetVoice(token.Get())) || FAILED(speaker->SetRate(speed)) ||
        FAILED(CreateStreamOnHGlobal(nullptr, TRUE, &memory)) ||
        FAILED(CoCreateInstance(CLSID_SpStream, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&wave)))) return 0;

    WAVEFORMATEX format = { WAVE_FORMAT_PCM, 1, 22050, 44100, 2, 16, 0 };
    if (FAILED(wave->SetBaseStream(memory.Get(), SPDFID_WaveFormatEx, &format)) ||
        FAILED(speaker->SetOutput(wave.Get(), FALSE)) ||
        FAILED(speaker->Speak(text, SPF_IS_NOT_XML, nullptr))) return 0;
    STATSTG info{};
    if (FAILED(memory->Stat(&info, STATFLAG_NONAME)) || info.cbSize.QuadPart > 2ULL * capacity ||
        FAILED(memory->Seek({}, STREAM_SEEK_SET, nullptr))) return 0;
    ULONG bytes = 0;
    if (FAILED(memory->Read(result, info.cbSize.LowPart, &bytes)) || bytes != info.cbSize.LowPart) return 0;
    return static_cast<int>(bytes / 2);
}

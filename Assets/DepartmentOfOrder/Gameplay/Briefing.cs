using static Veyr.Letterpress;

namespace Veyr
{
    public sealed partial class Session
    {
        // Terms of office mirror the reducer's priority order. The file never
        // predicts a winner. The last accepted order can still change the outcome.
        bool Alarm=>state.Stability<35 || state.Services<29 || state.Tension>=78 ||
            state.Loyalty<40 || (state.Trust<42 && state.Ceremony>state.Ledger);
        string Watch=>state.Stability<35?T("briefing.order-35"):state.Services<29?T("briefing.service-29"):
            state.Tension>=78?T("briefing.heat-78"):state.Loyalty<40?T("briefing.loyalty-40"):
            state.Trust<42 && state.Ceremony>state.Ledger?T("briefing.trust-42"):
            state.Empty&&state.Day<10?T("briefing.biscuits-2"):state.Credits<3?T("briefing.cash-low"):state.Day==10?T("briefing.final-shift"):"";
        string Liability=>state.Stability<35?T("briefing.vale-has-counted"):
            state.Services<29?T("briefing.works-sent-a"):
            state.Tension>=78?T("briefing.the-square-is"):
            state.Loyalty<40?T("briefing.sable-is-trying"):
            T("briefing.malk-has-kept");

        void Dossier()
        {
            ui.Paper(T("briefing.irena-vale-strictly"),T("briefing.how-to-inherit"),
                state.Biscuits?T("briefing.i-have-listed-2",Shift.Tin):T("briefing.i-have-listed"),94);
            ui.Type(T("briefing.the-city-at"),186,290,904,29,ScaleLabel,Gold,true);
            ui.Type(T("briefing.order-needs-35",state.Stability,state.Services,state.Tension),186,318,904,37,ScaleChoice);
            ui.Type(T("briefing.your-witnesses"),186,362,904,29,ScaleLabel,Gold,true);
            ui.Type(T("briefing.keep-loyalty-at",state.Loyalty,state.Trust),186,391,904,64,ScaleChoice);
            ui.Type(T("briefing.the-top-floor"),186,459,904,29,ScaleLabel,Gold,true);
            ui.Type(T("briefing.for-sables-chair"),186,488,904,61,ScaleChoice);
            ui.Choice(T("briefing.return-the-brief"),focus,186,555,902,46);
            ui.Foot(PatronLine);
        }
    }
}

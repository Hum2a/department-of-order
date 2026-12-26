using static Veyr.Letterpress;

namespace Veyr
{
    public sealed partial class Session
    {
        // Terms of office mirror the reducer's priority order. The file never
        // predicts a winner. The last accepted order can still change the outcome.
        bool Alarm=>state.Stability<35 || state.Services<29 || state.Tension>=78 ||
            state.Loyalty<40 || (state.Trust<42 && state.Ceremony>state.Ledger);
        string Watch=>state.Stability<35?"!  ORDER < 35":state.Services<29?"!  SERVICE < 29":
            state.Tension>=78?"!  HEAT >= 78":state.Loyalty<40?"!  LOYALTY < 40":
            state.Trust<42 && state.Ceremony>state.Ledger?"!  TRUST < 42":
            state.Credits<3?"CASH LOW":state.Day==10?"FINAL SHIFT":"";
        string Liability=>state.Stability<35?"Vale has counted the chairs. Below 35 Order, there is no cabinet to inherit.":
            state.Services<29?"Works sent a candle. Reach 29 Services before the final signature or lose the grid.":
            state.Tension>=78?"The square is louder than the bell. Finish below 78 Heat to keep your office.":
            state.Loyalty<40?"Sable is trying your key. Finish with at least 40 Loyalty to keep him out.":
            "Malk has kept the carbon. Reach 42 Trust or bring Ledger level with Ceremony.";

        void Dossier()
        {
            ui.Paper("IRENA VALE     /     STRICTLY INTERNAL","How to inherit the chair",
                "I have listed the conditions under which the cabinet will permit you to replace it. Please burn this copy. The original is in your personnel file.",94);
            ui.Type("THE CITY     /     AT THE FINAL SIGNATURE",186,290,904,29,17,Gold,true);
            ui.Type($"Order {state.Stability} needs 35.   Services {state.Services} needs 29.   Heat {state.Tension} must stay below 78.",186,318,904,37,21);
            ui.Type("YOUR WITNESSES",186,362,904,29,17,Gold,true);
            ui.Type($"Keep Loyalty at 40 or more. If Ceremony outranks Ledger, keep Trust at 42 or more.\nYour file shows {state.Loyalty} Loyalty and {state.Trust} Trust.",186,391,904,64,20);
            ui.Type("THE TOP FLOOR",186,459,904,29,17,Gold,true);
            ui.Type("For Sable's chair, finish as Director with 62 Loyalty, 48 Trust and one office at 55. Low Order or high Heat can cost you a grade overnight.",186,488,904,61,20);
            ui.Choice("Return the brief to the ledger",focus,186,555,902,46);
            ui.Foot(PatronLine);
        }
    }
}

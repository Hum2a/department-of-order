namespace Veyr
{
    // The one ledger a run may be keeping. Costs nothing when nobody is keeping one.
    public static class Frames
    {
        public static FrameLedger Book;
        public static FrameLedger.Span Mark(string cause)=>Book==null?default:Book.Mark(cause);
    }
}

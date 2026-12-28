using System;
using UnityEngine;

namespace Veyr
{
    // The sound system can make the game stand and wait. Review runs report any step that takes too long.
    public static class Waits
    {
        static readonly bool on=Application.isBatchMode;
        public static void Time(string what,Action step)
        {
            if(!on){step();return;}
            var clock=System.Diagnostics.Stopwatch.StartNew();step();
            double ms=clock.Elapsed.TotalMilliseconds;
            if(ms>3)Debug.Log($"DOO WAIT {what} {ms:F1} ms at {UnityEngine.Time.realtimeSinceStartup:F1}");
        }
    }
}

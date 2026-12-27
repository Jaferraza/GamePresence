using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
[assembly: AssemblyTitle("Game Presence session")]
[assembly: AssemblyDescription("Idle local session for Game Presence")]
class Helper {
    static int Main(string[] args) {
        try {
            if (args.Length != 2) return 1;
            int ms = int.Parse(args[1]);
            using (var parent = Process.GetProcessById(int.Parse(args[0]))) {
                if (ms < 0 || parent.StartTime > Process.GetCurrentProcess().StartTime) return 1;
                parent.WaitForExit(ms == 0 ? Timeout.Infinite : ms);
            }
            return 0;
        } catch { return 1; }
    }
}

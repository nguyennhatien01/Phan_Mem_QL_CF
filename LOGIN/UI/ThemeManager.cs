using System;

namespace LOGIN.UI
{
    // Lightweight ThemeManager to satisfy calls from Program.Main.
    // Currently a no-op but kept for future automation (e.g., auto-theme refresh).
    public static class ThemeManager
    {
        public static void Start()
        {
            // no-op: reserved for background theme updates if needed
        }

        public static void Stop()
        {
            // no-op
        }
    }
}

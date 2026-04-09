using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LOGIN.UI
{
    public static class Theme
    {
        // Centralized primary color used by forms when they expect a theme primary
        // Switched to white on black theme (tr?ng / ðen)
        public static Color Primary => Color.White;

        // Secondary / accent colors
        public static Color PrimaryText => Color.White;
        public static Color Background => Color.Black;
        // Use primary color as the default foreground/accent to keep accents consistent
        public static Color Foreground => Primary;
        // Accent color used for borders/text where previously linen was used — keep it white for high contrast
        public static Color Accent => Color.White;

        // Apply theme only to controls that still use default system colors to avoid
        // overriding explicit choices in code (prevents duplicate/conflicting colors).
        public static void ApplyFormAndControls(Form f)
        {
            if (f == null) return;

            try
            {
                f.SuspendLayout();

                // Apply to form itself
                if (IsDefaultBackColor(f.BackColor)) f.BackColor = Background;
                if (IsDefaultForeColor(f.ForeColor)) f.ForeColor = Foreground;

                foreach (var c in GetAllControls(f))
                {
                    try
                    {
                        if (c is Button btn)
                        {
                            // Only adjust buttons that still have default system color
                            if (IsDefaultBackColor(btn.BackColor))
                            {
                                btn.BackColor = Background;
                                btn.ForeColor = Foreground;
                                btn.FlatStyle = FlatStyle.Flat;
                            }
                        }
                        else if (c is Label || c is ListView || c is TextBox || c is ComboBox || c is GroupBox)
                        {
                            if (IsDefaultBackColor(c.BackColor)) c.BackColor = Background;
                            if (IsDefaultForeColor(c.ForeColor)) c.ForeColor = Foreground;
                        }
                        else
                        {
                            // generic control
                            if (IsDefaultBackColor(c.BackColor)) c.BackColor = Background;
                            if (IsDefaultForeColor(c.ForeColor)) c.ForeColor = Foreground;
                        }
                    }
                    catch { }
                }
            }
            finally
            {
                try { f.ResumeLayout(); } catch { }
            }
        }

        static bool IsDefaultBackColor(Color c)
        {
            return c == SystemColors.Control || c == Color.Empty || c.A == 0 || c == SystemColors.Window;
        }

        static bool IsDefaultForeColor(Color c)
        {
            return c == SystemColors.ControlText || c == Color.Empty || c.A == 0;
        }

        static IEnumerable<Control> GetAllControls(Control root)
        {
            var stack = new Stack<Control>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var c = stack.Pop();
                foreach (Control child in c.Controls)
                {
                    yield return child;
                    if (child.HasChildren) stack.Push(child);
                }
            }
        }
    }
}

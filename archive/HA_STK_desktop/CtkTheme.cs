using System.Drawing;
using System.Windows.Forms;

namespace HA_STK
{
    // Colors taken from HA CTK (ctk_2024 KCS_* brushes), so HA STK matches it visually.
    // Presentation only: this class changes colors and button style, never data or behavior.
    internal static class CtkTheme
    {
        internal static readonly Color Primary = Color.FromArgb(0x4C, 0xAF, 0x50);       // KCS_PrimaryColor
        internal static readonly Color Dark = Color.FromArgb(0x38, 0x8E, 0x3C);          // KCS_DarkPrimaryColor
        internal static readonly Color Light = Color.FromArgb(0xC8, 0xE6, 0xC9);         // KCS_LightPrimaryColor
        internal static readonly Color Accent = Color.FromArgb(0x8B, 0xC3, 0x4A);        // KCS_AccentColor
        internal static readonly Color Border = Color.FromArgb(0xA5, 0xD6, 0xA7);        // row border between Light and Dark
        internal static readonly Color Text = Color.FromArgb(0x21, 0x21, 0x21);          // KCS_TextPrimaryColor
        internal static readonly Color TextOnPrimary = Color.White;                     // KCS_TextIconColor

        // Apply the CTK look to every control under root (form, groups, buttons, fields).
        internal static void Apply(Control root)
        {
            foreach (Control c in root.Controls)
            {
                ApplyTo(c);
                Apply(c);
            }
        }

        private static void ApplyTo(Control c)
        {
            if (c is Form)
            {
                c.BackColor = Color.White;
                c.ForeColor = Text;
            }
            else if (c is MenuStrip)
            {
                c.BackColor = Color.White;
                c.ForeColor = Text;
            }
            else if (c is GroupBox)
            {
                c.ForeColor = Dark;
            }
            else if (c is Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.BackColor = Primary;
                b.ForeColor = TextOnPrimary;
                b.FlatAppearance.BorderColor = Dark;
                b.FlatAppearance.MouseOverBackColor = Dark;
                b.FlatAppearance.MouseDownBackColor = Dark;
                b.UseVisualStyleBackColor = false;
            }
            else if (c is TextBox || c is ComboBox)
            {
                c.BackColor = Color.White;
                c.ForeColor = Text;
            }
            else if (c is CheckBox || c is Label)
            {
                c.ForeColor = Text;
            }
        }
    }
}

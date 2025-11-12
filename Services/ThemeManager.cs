using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp.Services
{
    public static class ThemeManager
    {
        // --- Theme Colors ---
        public static readonly Color PrimaryWhite = Color.White;
        public static readonly Color AccentGreen = ColorTranslator.FromHtml("#2ecc71");
        public static readonly Color LightBackground = ColorTranslator.FromHtml("#3e8ede");
        public static readonly Color ErrorRed = Color.FromArgb(220, 53, 69);
        private static readonly Color StaffPurple = Color.FromArgb(156, 39, 176);

        public static void ApplyTheme(Form form)
        {
            form.BackColor = LightBackground;
            form.ForeColor = PrimaryWhite;

            foreach (Control control in form.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor = LightBackground;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = AccentGreen;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                else if (control is Label lbl)
                {
                    lbl.ForeColor = PrimaryWhite;
                }
                else if (control is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.Black;
                }
                else if (control is RichTextBox rtb)
                {
                    rtb.BackColor = Color.White;
                    rtb.ForeColor = Color.Black;
                }
                else if (control is ComboBox cmb)
                {
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.Black;
                }
            }
        }
    }
}


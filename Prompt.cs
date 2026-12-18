using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spotibai
{
    public static class Prompt
    {
        public static string Show(string text)
        {
            using (Form f = new Form())
            {
                f.Text = "SpotiBai";
                f.Width = 320; f.Height = 150;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MaximizeBox = false; f.MinimizeBox = false;

                Label l = new Label { Left = 12, Top = 12, Width = 280, Text = text };
                TextBox t = new TextBox { Left = 12, Top = 36, Width = 280 };
                Button ok = new Button { Text = "OK", Left = 216, Top = 68, Width = 76, DialogResult = DialogResult.OK };
                ok.Click += (s, a) => f.Close();

                f.Controls.AddRange(new Control[] { l, t, ok });
                f.AcceptButton = ok;
                return f.ShowDialog() == DialogResult.OK ? t.Text : null;
            }
        }
    }
}

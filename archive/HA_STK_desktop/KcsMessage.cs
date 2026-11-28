using System.Drawing;
using System.Windows.Forms;

namespace HA_STK
{
    // "Thông báo" message dialog. Button captions from the vmessagebox view: Đồng ý / Không / Hủy bỏ.
    // Message text is passed in by the caller; the original code-side texts are not recovered yet.
    internal static class KcsMessage
    {
        public static DialogResult Show(IWin32Window owner, string message, MessageBoxButtons buttons = MessageBoxButtons.OK)
        {
            using (var f = new Form())
            {
                f.Font = new Font("Microsoft Sans Serif", 9F);
                f.Text = "Thông báo";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(360, 130);

                var lbl = new Label { Text = message, Location = new Point(16, 16), Size = new Size(328, 60) };
                f.Controls.Add(lbl);

                var result = DialogResult.None;
                int x = 360 - 16;
                var list = new System.Collections.Generic.List<Button>();
                if (buttons == MessageBoxButtons.OK) list.Add(MakeButton("Đồng ý", DialogResult.OK));
                else if (buttons == MessageBoxButtons.YesNo) { list.Add(MakeButton("Đồng ý", DialogResult.Yes)); list.Add(MakeButton("Không", DialogResult.No)); }
                else if (buttons == MessageBoxButtons.YesNoCancel) { list.Add(MakeButton("Đồng ý", DialogResult.Yes)); list.Add(MakeButton("Không", DialogResult.No)); list.Add(MakeButton("Hủy bỏ", DialogResult.Cancel)); }
                else if (buttons == MessageBoxButtons.OKCancel) { list.Add(MakeButton("Đồng ý", DialogResult.OK)); list.Add(MakeButton("Hủy bỏ", DialogResult.Cancel)); }
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    x -= 90;
                    list[i].Location = new Point(x, 84);
                    f.Controls.Add(list[i]);
                    x -= 8;
                }
                f.AcceptButton = list.Count > 0 ? list[0] : null;
                f.CancelButton = list.Count > 0 ? list[list.Count - 1] : null;

                f.ShowDialog(owner);
                result = f.DialogResult;
                return result;
            }
        }

        private static Button MakeButton(string text, DialogResult dr)
        {
            return new Button { Text = text, DialogResult = dr, Size = new Size(90, 30) };
        }
    }
}

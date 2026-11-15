using System.Drawing;
using System.Windows.Forms;

namespace BepNhanh.GUI
{
    partial class InputForm
    {
        private FlowLayoutPanel body;

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Nhập thông tin";
            ClientSize = new Size(490, 430);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 248, 246);
            ForeColor = Color.FromArgb(20, 42, 38);
            body = new FlowLayoutPanel();
            body.Name = "body";
            body.Dock = DockStyle.Fill;
            body.FlowDirection = FlowDirection.TopDown;
            body.WrapContents = false;
            body.AutoScroll = true;
            body.Padding = new Padding(18);
            Controls.Add(body);
            Name = "InputForm";
            ResumeLayout(false);
        }
    }
}

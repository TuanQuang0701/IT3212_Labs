namespace Labs
{
    partial class frmBaoCao
    {
        System.ComponentModel.IContainer components = null;
        internal CrystalDecisions.Windows.Forms.CrystalReportViewer viewer;
        internal System.Windows.Forms.ComboBox cboLoai;
        internal System.Windows.Forms.TextBox txtKhoa, txtMin, txtMax, txtTop, txtHK;
        internal System.Windows.Forms.Button btnView, btnPdf, btnExcel, btnGridExcel;
        internal System.Windows.Forms.Label lblReport;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.Text = "Trung tâm báo cáo Crystal";
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            cboLoai = new System.Windows.Forms.ComboBox
            {
                Left = 15,
                Top = 30,
                Width = 170,
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            };
            txtKhoa = new System.Windows.Forms.TextBox
            {
                Left = 200,
                Top = 30,
                Width = 120
            };
            txtMin = new System.Windows.Forms.TextBox
            {
                Left = 335,
                Top = 30,
                Width = 80,
                Text = "0"
            };
            txtMax = new System.Windows.Forms.TextBox
            {
                Left = 430,
                Top = 30,
                Width = 80,
                Text = "10"
            };
            txtTop = new System.Windows.Forms.TextBox
            {
                Left = 525,
                Top = 30,
                Width = 80,
                Text = "10"
            };
            txtHK = new System.Windows.Forms.TextBox
            {
                Left = 620,
                Top = 30,
                Width = 70,
                Text = "1"
            };
            var c1 = new System.Windows.Forms.Label
            {
                Left = 15,
                Top = 8,
                Text = "Loại báo cáo"
            };
            var c2 = new System.Windows.Forms.Label
            {
                Left = 200,
                Top = 8,
                Text = "Khoa / trống tất cả"
            };
            var c3 = new System.Windows.Forms.Label
            {
                Left = 335,
                Top = 8,
                Text = "Điểm từ"
            };
            var c4 = new System.Windows.Forms.Label
            {
                Left = 430,
                Top = 8,
                Text = "Đến"
            };
            var c5 = new System.Windows.Forms.Label
            {
                Left = 525,
                Top = 8,
                Text = "Top N"
            };
            var c6 = new System.Windows.Forms.Label
            {
                Left = 620,
                Top = 8,
                Text = "Học kỳ"
            };
            btnView = new System.Windows.Forms.Button
            {
                Left = 710,
                Top = 28,
                Width = 100,
                Text = "Xem trước"
            };
            btnView.Click += View_Click;
            btnPdf = new System.Windows.Forms.Button
            {
                Left = 820,
                Top = 28,
                Width = 95,
                Text = "Xuất PDF"
            };
            btnPdf.Click += Export_Click;
            btnExcel = new System.Windows.Forms.Button
            {
                Left = 925,
                Top = 28,
                Width = 100,
                Text = "Crystal Excel"
            };
            btnExcel.Click += Export_Click;
            btnGridExcel = new System.Windows.Forms.Button
            {
                Left = 1035,
                Top = 28,
                Width = 125,
                Text = "Dữ liệu XLSX"
            };
            btnGridExcel.Click += GridExcel_Click;
            viewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer
            {
                Left = 15,
                Top = 70,
                Width = 1145,
                Height = 650,
                Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom,
                ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
            };
            lblReport = new System.Windows.Forms.Label
            {
                Left = 15,
                Top = 735,
                Width = 1145,
                Height = 30,
                Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom,
                Text = "Chọn báo cáo và bấm Xem trước."
            };
            this.Controls.AddRange(new System.Windows.Forms.Control[] { cboLoai, txtKhoa, txtMin, txtMax, txtTop, txtHK, c1, c2, c3, c4, c5, c6, btnView, btnPdf, btnExcel, btnGridExcel, viewer, lblReport });
        }
    }
}

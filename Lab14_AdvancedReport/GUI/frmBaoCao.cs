using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Labs.BUS;

namespace Labs
{
    public partial class frmBaoCao : Form
    {
        ReportDocument report;
        DataTable current;
        public frmBaoCao()
        {
            InitializeComponent();
            cboLoai.Items.AddRange(new object[] { "SinhVien", "SinhVienNhom", "Khoa", "HocPhan", "ThongKe", "Top", "DangKy", "BieuDo" });
            cboLoai.SelectedIndex = 0;
            FormClosed += (s, e) => ReleaseReport();
        }

        void ReleaseReport()
        {
            viewer.ReportSource = null;
            if (report != null)
            {
                report.Close();
                report.Dispose();
                report = null;
            }
        }

        void Guard(Action action)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                try
                {
                    Logger.Write("ERROR", "Báo cáo Crystal", e);
                }
                catch
                {
                }

                MessageBox.Show(e.Message, "Báo cáo");
            }
        }

        internal void LoadReport(string type, string khoa, decimal min, decimal max, int top, int semester)
        {
            var data = ReportDataService.Get(type, khoa, min, max, top, semester);
            string file = type == "Top" ? "SinhVien" : type;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", file + ".rpt");
            if (!File.Exists(path))
                throw new FileNotFoundException("Thiếu mẫu RPT: " + path);
            ReleaseReport();
            report = new ReportDocument();
            try
            {
                report.Load(path);
                report.SetDataSource(data);
                report.SetParameterValue("pTenKhoa", string.IsNullOrWhiteSpace(khoa) ? "Tất cả" : khoa);
                string scope=(type=="SinhVien"||type=="SinhVienNhom"||type=="Top")?("Khoa: "+(string.IsNullOrWhiteSpace(khoa)?"Tất cả":khoa)+"; điểm "+min+" đến "+max+(type=="Top"?"; Top "+top:"")):type=="DangKy"?"Học kỳ "+semester:"Toàn bộ dữ liệu";
                report.DataDefinition.FormulaFields["TieuDe"].Text="\""+(type+" - "+scope).Replace("\"","\"\"")+"\"";
                current = data;
                viewer.ReportSource = report;
                lblReport.Text = data.Rows.Count + " dòng. Crystal Reports SP40 x64.";
            }
            catch
            {
                ReleaseReport();
                throw;
            }
        }

        void View_Click(object s, EventArgs e)
        {
            Guard(() => LoadReport(Convert.ToString(cboLoai.SelectedItem), txtKhoa.Text.Trim(), decimal.Parse(txtMin.Text, System.Globalization.CultureInfo.InvariantCulture), decimal.Parse(txtMax.Text, System.Globalization.CultureInfo.InvariantCulture), int.Parse(txtTop.Text), int.Parse(txtHK.Text)));
        }

        void Export_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                if (report == null)
                    throw new InvalidOperationException("Xem trước báo cáo trước khi xuất.");
                bool pdf = s == btnPdf;
                using (var d = new SaveFileDialog
                {
                    Filter = pdf ? "PDF|*.pdf" : "Excel Workbook|*.xls"
                }

                )
                    if (d.ShowDialog() == DialogResult.OK)
                    {
                        report.ExportToDisk(pdf ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, d.FileName);
                        lblReport.Text = "Đã xuất " + d.FileName;
                    }
            });
        }

        void GridExcel_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                if (current == null)
                    throw new InvalidOperationException("Nạp báo cáo trước.");
                using (var d = new SaveFileDialog
                {
                    Filter = "Excel Workbook|*.xlsx"
                }

                )
                    if (d.ShowDialog() == DialogResult.OK)
                        ExcelService.Export(current, d.FileName);
            });
        }
    }
}

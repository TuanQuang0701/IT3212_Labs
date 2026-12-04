using System;
using System.Data;
using System.Globalization;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace BepNhanh.GUI
{
    internal static class CrystalRevenueReport
    {
        private const string CrystalIdentity = ", Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304";

        public static void Export(DataTable results, string destination) => Render(results,destination,false);
        public static void Preview(DataTable results) => Render(results,null,true);
        private static void Render(DataTable results, string destination,bool preview)
        {
            string template = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "DoanhThuTemplate.rpt");
            if (!File.Exists(template)) throw new FileNotFoundException("Không tìm thấy mẫu Crystal Reports.", template);

            Type documentType;
            Type formatType;
            try
            {
                documentType = Assembly.Load("CrystalDecisions.CrystalReports.Engine" + CrystalIdentity)
                    .GetType("CrystalDecisions.CrystalReports.Engine.ReportDocument", true);
                formatType = Assembly.Load("CrystalDecisions.Shared" + CrystalIdentity)
                    .GetType("CrystalDecisions.Shared.ExportFormatType", true);
            }
            catch (FileNotFoundException ex)
            {
                throw new InvalidOperationException("Cần cài SAP Crystal Reports runtime 64 bit để xuất báo cáo.", ex);
            }

            var culture = CultureInfo.GetCultureInfo("vi-VN");
            using (var dataSet = new DataSet("BepNhanhReports"))
            {
                var data = dataSet.Tables.Add("DoanhThuReport");
                foreach (string name in new[] { "NgayGiao", "NhaHang", "SoDon", "DoanhThu" })
                    data.Columns.Add(name, typeof(string));
                // Crystal rewrites the input report when creating a report from a dataset.
                string workingReport = Path.Combine(Path.GetTempPath(), "BepNhanh-" + Guid.NewGuid().ToString("N") + ".rpt");
                File.Copy(template, workingReport);
                try
                {
                    object report = Activator.CreateInstance(documentType);
                    try
                    {
                        documentType.GetMethod("Load", new[] { typeof(string) }).Invoke(report, new object[] { workingReport });
                        var arguments = new[] { dataSet, data.TableName, report };
                        documentType.GetMethod("CreateReportFromDataSet",
                            new[] { typeof(DataSet), typeof(string), documentType.MakeByRefType() })
                            .Invoke(null, arguments);
                        if (!ReferenceEquals(report, arguments[2]))
                        {
                            var templateReport = (IDisposable)report;
                            report = arguments[2];
                            templateReport.Dispose();
                        }
                        FormatReport(report);
                        foreach (DataRow row in results.Rows)
                            data.Rows.Add(((DateTime)row["Ngày giao"]).ToString("dd/MM/yyyy", culture),
                                (string)row["Nhà hàng"], ((int)row["Số đơn"]).ToString(culture),
                                ((decimal)row["Doanh thu"]).ToString("N0", culture));
                        documentType.GetMethod("SetDataSource", new[] { typeof(DataTable) }).Invoke(report, new object[] { data });
                        if(preview)
                        {
                            var viewerType=Assembly.Load("CrystalDecisions.Windows.Forms"+CrystalIdentity)
                                .GetType("CrystalDecisions.Windows.Forms.CrystalReportViewer",true);
                            using(var form=new UngDungForm {Text="Báo cáo doanh thu",Width=1100,Height=750})
                            using(var viewer=(System.Windows.Forms.Control)Activator.CreateInstance(viewerType))
                            {
                                viewer.Dock=System.Windows.Forms.DockStyle.Fill;
                                viewerType.GetProperty("ReportSource").SetValue(viewer,report);
                                form.Controls.Add(viewer);form.ShowDialog();
                            }
                        }
                        else
                            documentType.GetMethod("ExportToDisk", new[] { formatType, typeof(string) })
                                .Invoke(report, new[] { Enum.Parse(formatType, "PortableDocFormat"), destination });
                        BepNhanh.DAL.NhatKyDAL.Record(preview?"Xem Crystal Reports":"Xuất PDF","Báo cáo doanh thu","Hoàn tất với "+results.Rows.Count+" dòng",true);
                    }
                    finally
                    {
                        ((IDisposable)report).Dispose();
                    }
                }
                catch (TargetInvocationException ex) when (ex.InnerException != null)
                {
                    ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                    throw;
                }
                finally
                {
                    try { File.Delete(workingReport); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }
        private static void FormatReport(dynamic report)
        {
            string[] titles = { "Ngày giao", "Nhà hàng", "Số đơn", "Doanh thu COD (đồng)" };
            int[] widths = { 1800, 4100, 1100, 2500 };
            report.SummaryInfo.ReportTitle = "Bếp Nhanh - Báo cáo doanh thu COD";
            report.PrintOptions.PrinterName = "";
            using (var regular = new Font("Arial", 10))
            using (var bold = new Font("Arial", 10, FontStyle.Bold))
            {
                foreach (dynamic part in report.ReportDefinition.Sections)
                {
                    string kind = part.Kind.ToString();
                    int index = 0;
                    int left = 0;
                    foreach (dynamic item in part.ReportObjects)
                    {
                        if (index >= titles.Length)
                        {
                            if (kind == "PageHeader") item.ObjectFormat.EnableSuppress = true;
                            continue;
                        }
                        if (kind == "PageHeader" && (item.GetType().Name == "TextObject" || item.GetType().Name == "FieldHeadingObject"))
                        {
                            item.Text = titles[index];
                            item.ApplyFont(bold);
                        }
                        else if (kind == "Detail" && item.GetType().Name == "FieldObject")
                        {
                            item.ApplyFont(regular);
                        }
                        else
                        {
                            if (kind == "PageHeader") item.ObjectFormat.EnableSuppress = true;
                            continue;
                        }
                        item.Left = left;
                        item.Top = 0;
                        item.Width = widths[index] - 100;
                        item.Height = 340;
                        left += widths[index++];
                    }
                }
            }
        }
    }
}

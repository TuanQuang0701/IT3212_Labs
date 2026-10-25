Lab 13 - Lập trình .NET IT3212
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
1. Mở Lab13_CrystalReport.sln bằng Visual Studio có .NET desktop development và .NET Framework 4.8.
2. Chạy Database/Lab07_QLSinhVien.sql trong SSMS. Script dùng CSDL QLSinhVien và không xóa dữ liệu cũ.
3. App.config mặc định instance .\SQLEXPRESS, Windows Authentication. Đổi Data Source nếu máy dùng instance khác.
4. Ctrl + F5 để chạy. Xem giao diện bằng GUI/frmMain.cs > Shift + F7.
5. Chạy EXE trong Publish nếu không cần mở Visual Studio; phải chép cả thư mục.

Sử dụng
Menu Báo cáo Crystal ở thanh dưới mở trung tâm báo cáo. Chọn SinhVien/Khoa/HocPhan rồi Xem trước. Có nút Xuất PDF và Crystal Excel. Bản RPT và PDF/XLS mẫu nằm trong Reports và KetQua.

Các bài đã cài đặt
1. Kiểm tra môi trường Crystal Reports
2. Tạo truy vấn nguồn báo cáo
3. Tạo DataTable cho báo cáo
4. Hiển thị báo cáo trên CrystalReportViewer
5. Xuất báo cáo ra PDF
6. Báo cáo danh sách khoa
7. Định dạng báo cáo
8. Báo cáo danh sách học phần
9. Tích hợp menu Báo cáo
10. Kiểm thử in và xuất

Dữ liệu thử
- 24 sinh viên SV001..SV024, 3 khoa CNTT/OTO/KT, 5 học phần NET/SQL/OOP/WEB/ENG.
- Thêm thử mã SV025, tên Lê Tuấn Quang, ngày 01/01/2005, khoa CNTT, điểm 8.5.
- Mã không trùng; email có thể trống. Ngày dd/MM/yyyy, điểm dùng dấu chấm.
- Thử dữ liệu sai: điểm -1/11, mã trùng, khoa BAD, email trùng.
- Bài transaction: thêm SV mới với NET,SQL để commit; nút Rollback cố ý dùng BAD_HP.

Kiểm tra và bộ nộp
- Build Release không lỗi; kết quả kiểm tra SQL, authentication, backup và giao diện nằm trong KetQua.
- Ảnh giao diện lấy từ Form chạy thật qua DrawToBitmap; ảnh báo cáo dựng từ PDF Crystal xuất thật.
- Báo cáo Word có code chính cho đủ bài 1–10. Mã đầy đủ nằm trong các tệp .cs và .sql.
- Script backup/restore tạo database kiểm chứng riêng rồi dọn; không restore đè QLSinhVien gốc.

Crystal Reports
- Đã dùng Crystal Reports for Visual Studio SP40 x64, build 13.0.40.5789, assembly 13.0.4000.0.
- Project báo cáo chạy x64. Máy đích cần Crystal runtime SP40 x64 và .NET Framework 4.8.
- Mẫu RPT chỉnh được trong Crystal Designer. Nguồn sinh mẫu nằm trong Tests/ReportBuilder.
- Tải chính thức: https://origin.softwaredownloads.sap.com/public/site/index.html (chọn Crystal Reports for Visual Studio).
- Đã thử xem trước, PDF, XLS. Chưa in trên máy in vật lý hoặc thử runtime trên máy thứ hai.

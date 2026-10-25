Lab 14 - Lập trình .NET IT3212
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
1. Mở Lab14_AdvancedReport.sln bằng Visual Studio có .NET desktop development và .NET Framework 4.8.
2. Chạy Database/Lab07_QLSinhVien.sql trong SSMS. Script dùng CSDL QLSinhVien và không xóa dữ liệu cũ.
3. App.config mặc định instance .\SQLEXPRESS, Windows Authentication. Đổi Data Source nếu máy dùng instance khác.
4. Ctrl + F5 để chạy. Xem giao diện bằng GUI/frmMain.cs > Shift + F7.
5. Chạy EXE trong Publish nếu không cần mở Visual Studio; phải chép cả thư mục.

Sử dụng
Menu Báo cáo Crystal: chọn SinhVienNhom, ThongKe, Top, DangKy hoặc BieuDo. Khoa và khoảng điểm áp dụng cho SinhVien/SinhVienNhom/Top; học kỳ áp dụng DangKy. Báo cáo Khoa/HocPhan/ThongKe/BieuDo lấy toàn bộ danh mục. Xuất XLS từ Crystal, XLSX từ đúng dữ liệu đang lọc.

Các bài đã cài đặt
1. Báo cáo theo tham số khoa
2. Nhóm dữ liệu theo khoa
3. Thống kê điểm trung bình và xếp loại
4. Báo cáo theo khoảng điểm
5. Xuất Crystal Report sang Excel
6. Báo cáo top sinh viên
7. Báo cáo đăng ký theo học kỳ
8. Báo cáo có biểu đồ
9. Xuất DataGridView sang Excel
10. Trung tâm báo cáo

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

Lab 16 - Lập trình .NET IT3212
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
1. Mở Lab16_QLSinhVien.sln bằng Visual Studio có .NET desktop development và .NET Framework 4.8.
2. Chạy Database/Lab07_QLSinhVien.sql trong SSMS. Script dùng CSDL QLSinhVien và không xóa dữ liệu cũ.
3. App.config mặc định instance .\SQLEXPRESS, Windows Authentication. Đổi Data Source nếu máy dùng instance khác.
4. Ctrl + F5 để chạy. Xem giao diện bằng GUI/frmMain.cs > Shift + F7.
5. Chạy EXE trong Publish nếu không cần mở Visual Studio; phải chép cả thư mục.

Sử dụng
Đăng nhập rồi dùng các tab Sinh viên/Khoa/Học phần/Đăng ký. Chọn dòng để điền ô sửa, nhập mã mới để thêm. Tab Tìm kiếm và giao dịch có import/export Excel, Commit và Rollback. Dashboard có thống kê và biểu đồ. Báo cáo và quản trị có report, audit, backup. Viewer không được thay đổi dữ liệu, BUS cũng kiểm tra quyền.

Các bài đã cài đặt
1. Khởi tạo Solution và kiến trúc
2. Khởi tạo CSDL và Stored Procedure
3. Hoàn thiện CRUD và tìm kiếm
4. Nghiệp vụ nhiều bảng và Transaction
5. Báo cáo, logging và đóng gói
6. Phân quyền người dùng
7. Nhật ký thao tác
8. Nhập/xuất Excel
9. Dashboard thống kê
10. Sao lưu và phục hồi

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

Đăng nhập ứng dụng demo
- Admin: admin / Admin@123
- Chỉ xem: viewer / Viewer@123
- Đây là tài khoản ứng dụng trong bảng TaiKhoan, không phải login SQL Server.
- Mật khẩu lưu PBKDF2 SHA256 với salt ngẫu nhiên. Tài khoản demo chỉ tạo khi chưa có, không ghi đè tài khoản cũ.
- Nhập Excel dùng .xlsx; cột MaSV,HoTen,NgaySinh,GioiTinh,MaKhoa,DiemTB,Email. Ngày Excel hoặc dd/MM/yyyy; giới tính Nam/Nữ, True/False hoặc 1/0.
- Chỉ nhập khi không có lỗi từng dòng; lỗi SQL sẽ rollback toàn bộ. Không import lại các mã đã tồn tại.

Giới hạn kiểm chứng: đã chạy trên máy hiện tại và từ bản Publish sao chép riêng; chưa có máy sạch thứ hai để xác nhận triển khai.

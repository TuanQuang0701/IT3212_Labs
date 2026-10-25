Lab 15 - Lập trình .NET IT3212
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
1. Mở Lab15_Validation_Deployment.sln bằng Visual Studio có .NET desktop development và .NET Framework 4.8.
2. Chạy Database/Lab07_QLSinhVien.sql trong SSMS. Script dùng CSDL QLSinhVien và không xóa dữ liệu cũ.
3. App.config mặc định instance .\SQLEXPRESS, Windows Authentication. Đổi Data Source nếu máy dùng instance khác.
4. Ctrl + F5 để chạy. Xem giao diện bằng GUI/frmMain.cs > Shift + F7.
5. Chạy EXE trong Publish nếu không cần mở Visual Studio; phải chép cả thư mục.

Sử dụng
Các nút đánh số theo bài. Lỗi toàn cục thử sẽ thông báo rồi đóng ứng dụng theo thiết kế. Logs ở %LOCALAPPDATA%/IT3212/Logs. DPAPI mã hóa config theo người dùng/máy, không chép bản đã mã hóa sang máy khác.

Các bài đã cài đặt
1. Ngoại lệ nghiệp vụ tùy biến
2. Dịch vụ kiểm tra dữ liệu dùng chung
3. Ghi log vào tệp
4. Xử lý lỗi tập trung ở giao diện
5. Đọc cấu hình từ App.config
6. Global exception handler
7. Log xoay vòng
8. Mã hóa connection string
9. Kiểm tra trước khi chạy
10. Đóng gói ứng dụng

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

Giới hạn kiểm chứng: đã chạy trên máy hiện tại và từ bản Publish sao chép riêng; chưa có máy sạch thứ hai để xác nhận triển khai.

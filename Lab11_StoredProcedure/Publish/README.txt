Lab 11 - Lập trình .NET IT3212
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
1. Mở Lab11_StoredProcedure.sln bằng Visual Studio có .NET desktop development và .NET Framework 4.8.
2. Chạy Database/Lab07_QLSinhVien.sql trong SSMS. Script dùng CSDL QLSinhVien và không xóa dữ liệu cũ.
3. App.config mặc định instance .\SQLEXPRESS, Windows Authentication. Đổi Data Source nếu máy dùng instance khác.
4. Ctrl + F5 để chạy. Xem giao diện bằng GUI/frmMain.cs > Shift + F7.
5. Chạy EXE trong Publish nếu không cần mở Visual Studio; phải chép cả thư mục.

Sử dụng
Sinh viên: Thêm/Sửa/Xóa mềm/Tìm SP. Khoa: dùng ô Mã khoa và ô Họ tên làm tên khoa. Học phần: dùng Mã HP, Họ tên làm tên HP, Số tín chỉ. Các nút có nhãn riêng.

Các bài đã cài đặt
1. Tạo Stored Procedure thêm sinh viên
2. Stored Procedure cập nhật và xóa
3. Tầng DAL gọi Stored Procedure
4. Tầng BUS kiểm tra nghiệp vụ
5. Kết nối CRUD trên Form
6. CRUD bảng Khoa
7. Tìm kiếm bằng Stored Procedure
8. Kiểm tra email duy nhất
9. Xóa mềm sinh viên
10. Chuẩn hóa xử lý lỗi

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

Lab 09 - Lập trình .NET IT3212
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
1. Mở Lab09_SearchPaging.sln bằng Visual Studio có .NET desktop development và .NET Framework 4.8.
2. Chạy Database/Lab07_QLSinhVien.sql trong SSMS. Script dùng CSDL QLSinhVien và không xóa dữ liệu cũ.
3. App.config mặc định instance .\SQLEXPRESS, Windows Authentication. Đổi Data Source nếu máy dùng instance khác.
4. Ctrl + F5 để chạy. Xem giao diện bằng GUI/frmMain.cs > Shift + F7.
5. Chạy EXE trong Publish nếu không cần mở Visual Studio; phải chép cả thư mục.

Sử dụng
Xóa Mã và Họ tên để xem tất cả. Khoa trống là mọi khoa. Nút Tìm đa tiêu chí, Trang trước/sau, Đổi tăng/giảm. Cột sắp xếp chỉ MaSV/HoTen/DiemTB. Ô Chi tiết riêng ở dưới lưới.

Các bài đã cài đặt
1. Nạp SqlDataReader vào DataTable
2. Tìm kiếm gần đúng theo họ tên
3. Lọc theo khoa và khoảng điểm
4. Phân trang bằng OFFSET-FETCH
5. Hiển thị chi tiết dòng được chọn
6. Tìm kiếm đa tiêu chí
7. Sắp xếp theo lựa chọn
8. Lọc theo tuổi
9. Định dạng DataGridView
10. Xuất kết quả tìm kiếm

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

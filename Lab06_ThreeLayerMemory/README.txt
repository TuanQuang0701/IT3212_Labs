Lab 06 - DataGridView, ListView, TreeView và mô hình 3 lớp
Lê Tuấn Quang - 24000641 - DCCNTT15.C.1

Cách chạy
- Mở Lab06_ThreeLayerMemory.sln, chọn project rồi Ctrl + F5.
- Cần Visual Studio có .NET desktop development và .NET Framework 4.8.
- Không có Visual Studio: chạy EXE trong Publish (vẫn cần .NET Framework 4.8).
- Xem giao diện trước khi chạy: mở GUI/frmMain.cs, nhấn Shift + F7.
- Báo cáo Word có code chính theo từng bài; code đầy đủ trong thư mục nguồn.

Các bài
1, 2: chế độ Sinh viên, lưới BindingList và nút Thêm/Sửa/Xóa.
3, 8: ListView chi tiết, ImageList thông tin/cảnh báo theo điểm.
4: cây Khoa - Sinh viên; chọn node con để xem chi tiết ở thanh trạng thái.
5, 10: GUI gọi BUS; BUS kiểm tra và gọi DAL; DTO chứa dữ liệu.
6: chế độ Sản phẩm, tìm theo mã/tên, bấm Tìm / Sắp xếp để đổi tăng/giảm theo thành tiền; tổng là giá trị toàn bộ kho.
7: ở chế độ Sản phẩm, chuột phải cây để thêm, đổi tên, xóa danh mục/sản phẩm. Thêm sản phẩm từ các ô nhập. Xóa danh mục sẽ xóa cả sản phẩm con sau xác nhận.
9: sinh viên tự lưu CSV sau CRUD và đọc lại khi mở; Lưu CSV để xuất bản riêng.

Dữ liệu thử
- 9 sinh viên, CNTT/OTO/KT mỗi khoa 3 người.
- Thử SV10, Lê Tuấn Quang, 01/01/2005, CNTT, 8.5.
- Sản phẩm: SP10, Bút, danh mục Văn phòng, đơn giá 5000, số lượng 10.
- Giá trị 3 sản phẩm mẫu: 1.500.000 đồng.
- Điểm dùng dấu chấm; ngày dd/MM/yyyy. Mã khoa CNTT, OTO hoặc KT.
- Chọn dòng để điền ô sửa. Để thêm, thay mã đang chọn bằng mã chưa tồn tại.

Lưu dữ liệu
- Sinh viên: %LOCALAPPDATA%/IT3212/Lab06/sinhvien.csv, UTF8 có BOM.
- Sản phẩm và danh mục: bộ nhớ phiên chạy, mở lại sẽ về mẫu.
- Bản CSV xuất riêng không thay vị trí dữ liệu tự lưu.

Kiểm tra
- Đã build không lỗi; kiểm tra nghiệp vụ và Form trong Ket_qua_chay_thu.txt.
- Ảnh KetQua là ảnh ghi từ Form thật qua DrawToBitmap.
- Chạy kiểm tra riêng: Publish/Lab06_ThreeLayerMemory.exe --test "đường dẫn tuyệt đối tới thư mục có sẵn/ketqua.txt"

# Bếp Nhanh

Bài tập lớn .NET, đề 31. C# WinForms, .NET Framework 4.8, SQL Server.

1. Mở Database/BepNhanh.sql bằng SSMS và chạy toàn bộ script. Cơ sở dữ liệu được tạo là BepNhanhBTL. Khi tạo mới, chỉ có admin. Nếu đã có database từ bản cũ, chạy lại script để bổ sung bảng hồ sơ và giữ dữ liệu hiện có.
2. Mở BepNhanh.sln trong Visual Studio có .NET desktop development và targeting pack 4.8. Chọn BepNhanh.GUI làm Startup Project. Bấm F5 để chạy.
3. Mặc định dùng Windows Authentication với .\SQLEXPRESS. Nếu dùng instance khác, sửa connection string BepNhanh trong GUI/App.config hoặc BepNhanh.GUI.exe.config cạnh tệp EXE.

Tài khoản quản trị ban đầu là admin, mật khẩu BepNhanh@31. Muốn dùng các tài khoản và món mẫu bên dưới, chạy thêm Database/BepNhanh_DuLieuMau.sql sau khi chạy BepNhanh.sql.

| Vai trò | Tài khoản |
|---|---|
| Khách | khach |
| Nhà hàng | nhahang |
| Quản trị | admin |

Có thêm khach2, nhahang2 để thử giới hạn quyền.

## Thử luồng duyệt nhà hàng

1. Tại màn hình đăng nhập, chọn Đăng ký nhà hàng và điền thông tin quán. Thử đăng nhập lại để thấy trạng thái chờ duyệt.
2. Đăng nhập admin, mở tab Duyệt nhà hàng, chọn hồ sơ rồi duyệt hoặc từ chối kèm lý do.
3. Đăng nhập bằng tài khoản đã được duyệt, mở Thực đơn và thêm món. Đăng ký một tài khoản khách để kiểm tra quán và món hiển thị.
4. Thử từ chối một hồ sơ khác. Tài khoản nhận thông báo lý do khi đăng nhập.

## Demo COD trên một máy với dữ liệu mẫu

- Khách vào Chọn món, chọn Bếp Nhà, thêm món, mở giỏ hàng và đặt COD. Ví dụ nhập số 0912345678 và địa chỉ 15 Nguyễn Trãi.
- Nhà hàng mở Đơn hàng, nhận đơn, bấm Chuẩn bị rồi Sẵn sàng giao.
- Nhà hàng chọn Bắt đầu giao, rồi Đã giao. Ca giao lỗi dùng nút Giao thất bại và nhập lý do.
- Admin xem các đơn toàn hệ thống và báo cáo doanh thu.
- Khách bấm Tải đơn để xem kết quả, lịch sử và đánh giá. Admin/nhà hàng có thể xem doanh thu theo ngày giao.

CSDL giữ thiết kế đơn một nhà hàng và giá tại thời điểm đặt. Giỏ tồn tại trong phiên Windows Forms, phí giao đặt bằng 0 trong bản COD. Tài khoản tự đăng ký có vai trò khách. Admin quản lý tài khoản khách hàng và nhà hàng. Các đơn và lịch sử giao từ bản cũ vẫn xem được.

Mã nguồn chia DTO, DAL, BUS, GUI. Phạm vi hiện tại gồm quy trình COD, quản lý thực đơn, tài khoản, nhà hàng, đánh giá và báo cáo. Các use case GPS, tối ưu tuyến đường, voucher, thanh toán trực tuyến và đối soát/rút tiền của thiết kế PTTK cũ nằm ngoài bản này.

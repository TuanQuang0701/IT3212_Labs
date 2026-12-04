# Bếp Nhanh

Phần mềm quản lý đặt đồ ăn và giao hàng bằng C# Windows Forms, .NET Framework 4.8, SQL Server và Crystal Reports.

## Cấu trúc mã nguồn
- GUI: giao diện WinForms có Designer, chọn chức năng theo vai trò.
- BUS: xác thực, kiểm tra dữ liệu, quyền truy cập và quy tắc xử lý đơn.
- DAL: truy vấn SQL có tham số, giao dịch, nhật ký và thống kê.
- DTO: đối tượng tài khoản và dòng giỏ hàng.
- Database: script cấu trúc, stored procedure và nâng cấp cơ sở dữ liệu.
- KiemThu: mã kiểm thử chức năng và phân quyền.
- Setup: mã bộ cài.

## Chức năng
Khách chọn món, đặt đơn COD, theo dõi và đánh giá. Nhà hàng quản lý thực đơn, tiếp nhận đơn, chế biến tại Bếp, giao hàng và doanh thu của quán. Admin quản lý tài khoản, hồ sơ, nhật ký và hoa hồng nền tảng.

## Mở dự án
Mở BepNhanh.sln bằng Visual Studio với .NET desktop development và targeting pack .NET Framework 4.8. Chọn BepNhanh.GUI làm Startup Project. Chuỗi kết nối đặt tại GUI/App.config.

Chuẩn bị cơ sở dữ liệu trên SQL Server trước khi chạy. Crystal Reports cần runtime x64 tương ứng. Mẫu Reports/DoanhThuTemplate.rpt là tài nguyên của ứng dụng, không chứa dữ liệu doanh thu đã xuất.

Bản cập nhật này chỉ gồm mã nguồn và tài nguyên phát triển; bộ báo cáo, ảnh minh chứng và bản sao dữ liệu nộp bài được cung cấp riêng.

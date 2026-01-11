# Week 1 Progress Report

**Sinh viên:** Đặng Thành Thiện  
**MSSV:** 470124090  
**Tuần:** 1 (01/12/2025 - 07/12/2025)  
**Đề tài:** Hệ thống Tuyển dụng trực tuyến

---

## Công việc đã thực hiện

### 1. Nghiên cứu và phân tích yêu cầu
- Nghiên cứu các hệ thống tuyển dụng hiện có (LinkedIn, Indeed, TopCV)
- Phân tích bài toán và xác định phạm vi dự án
- Xác định 3 nhóm người dùng chính: Employee, Recruiter, Admin

### 2. Thiết kế kiến trúc hệ thống
- Lựa chọn công nghệ: ASP.NET Core 9.0, PostgreSQL, Docker
- Thiết kế kiến trúc 4 lớp (Presentation, BLL, DAL, Entity)
- Nghiên cứu Repository Pattern và Unit of Work Pattern

### 3. Thiết kế Database
- Thiết kế ERD với 7 bảng chính và 1 bảng trung gian
- Xác định quan hệ giữa các Entity
- Tạo danh sách các thuộc tính và ràng buộc

---

## Kết quả đạt được
✅ Hoàn thành phân tích yêu cầu  
✅ Thiết kế kiến trúc tổng thể  
✅ Thiết kế Database schema  

---

## Khó khăn gặp phải
- Cần tìm hiểu thêm về Repository Pattern và Unit of Work
- Chưa rõ cách triển khai file upload trong ASP.NET Core

---

## Kế hoạch tuần tiếp theo
- Setup môi trường development (Visual Studio, PostgreSQL)
- Khởi tạo project với 4 layers
- Implement Entity models và DbContext
- Tạo Migration đầu tiên

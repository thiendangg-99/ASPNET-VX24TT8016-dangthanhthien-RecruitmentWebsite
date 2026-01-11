# Week 4 Progress Report

**Sinh viên:** Đặng Thành Thiện  
**MSSV:** 470124090  
**Tuần:** 4 (22/12/2025 - 28/12/2025)  
**Đề tài:** Hệ thống Tuyển dụng trực tuyến

---

## Công việc đã thực hiện

### 1. Implement Employee Features (Razor Pages)
- **Pages/Register.cshtml & Register.cshtml.cs**: Form đăng ký Employee
- **Pages/Login.cshtml & Login.cshtml.cs**: Form đăng nhập với cookie auth
- **Pages/Index.cshtml**: Trang chủ hiển thị danh sách job postings
- **Pages/JobDetail.cshtml**: Chi tiết tin tuyển dụng
- **Pages/Employee/MyCVs.cshtml**: Quản lý CV (list, download, delete)
- **Pages/Employee/UploadCV.cshtml**: Upload CV (PDF, max 5MB)
- **Pages/Employee/ApplyJob.cshtml**: Form ứng tuyển công việc
- **Pages/Employee/MyApplications.cshtml**: Theo dõi trạng thái đơn ứng tuyển

### 2. Implement Recruiter Features
- **Pages/Recruiter/Jobs.cshtml**: Quản lý danh sách tin tuyển dụng
- **Pages/Recruiter/CreateJob.cshtml**: Tạo tin tuyển dụng mới
- **Pages/Recruiter/EditJob.cshtml**: Chỉnh sửa tin tuyển dụng
- **Pages/Recruiter/Applications.cshtml**: Quản lý hồ sơ ứng tuyển
- **Pages/Recruiter/Company.cshtml**: Cập nhật thông tin công ty

### 3. Implement Admin Features
- **Pages/Admin/Dashboard.cshtml**: Dashboard với statistics
- **Pages/Admin/Users.cshtml**: Quản lý người dùng, toggle active

### 4. UI/UX và Styling
- Tạo 4 layouts: _Layout (public), _EmployeeLayout, _RecruiterLayout, _AdminLayout
- Implement responsive design với Bootstrap 5
- Tạo CSS custom cho dashboard và forms
- Add Font Awesome icons

---

## Kết quả đạt được
✅ Hoàn thành 100% chức năng Employee  
✅ Hoàn thành 100% chức năng Recruiter  
✅ Hoàn thành 90% chức năng Admin  
✅ UI responsive trên mobile, tablet, desktop  
✅ File upload/download hoạt động tốt  

---

## Khó khăn gặp phải
- File upload validation phải xử lý cẩn thận (file size, extension)
- Phân quyền giữa các role cần test kỹ để tránh security issues
- Eager loading với Include() để tránh N+1 query problem

---

## Kế hoạch tuần tiếp theo
- Tạo DatabaseSeeder với test data
- Setup Docker và Docker Compose
- Viết README.md chi tiết
- Testing toàn bộ hệ thống
- Chuẩn bị báo cáo và demo

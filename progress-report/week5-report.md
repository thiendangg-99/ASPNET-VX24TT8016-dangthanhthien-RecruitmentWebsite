# Week 5 Progress Report

**Sinh viên:** Đặng Thành Thiện  
**MSSV:** 470124090  
**Tuần:** 5 (29/12/2025 - 04/01/2026)  
**Đề tài:** Hệ thống Tuyển dụng trực tuyến

---

## Công việc đã thực hiện

### 1. Database Seeding
- Implement DatabaseSeeder.cs trong DAL/SeedData
- Seed data bao gồm:
  - 1 Admin user: admin@jobhub.com
  - 5 Companies với logo và thông tin đầy đủ
  - 2 Recruiters tương ứng với 2 companies
  - 10 Majors (IT, Marketing, Sales, HR, Finance, etc.)
  - CompanyMajors mapping
  - 15 JobPostings với đầy đủ thông tin
  - 2 Employees với test accounts
  - 3 CVs đã upload
  - 5 Applications với các status khác nhau

### 2. Dockerization
- Tạo Dockerfile cho ASP.NET Core application
- Tạo docker-compose.yml với 2 services:
  - postgres: PostgreSQL 15 database
  - web: ASP.NET Core app
- Cấu hình volumes cho database persistence và file uploads
- Tạo .env file cho environment variables
- Test docker-compose up và migration tự động

### 3. Documentation
- Viết README.md chi tiết với:
  - Giới thiệu dự án
  - Công nghệ sử dụng
  - Kiến trúc 4 lớp
  - Database schema
  - Hướng dẫn cài đặt (với và không Docker)
  - Danh sách test accounts
  - Screenshots các tính năng
- Tạo file SETUP_GUIDE.md với hướng dẫn từng bước
- Viết COMMANDS.md với các lệnh Git và Docker thường dùng

### 4. Testing và Bug Fixes
- Test toàn bộ user flows cho 3 roles
- Fix bugs:
  - File download không đúng extension
  - Toggle active job posting không cập nhật UI
  - Dashboard statistics tính sai tháng
  - Authorization check thiếu ở một số pages
- Test responsive design trên nhiều devices

### 5. Git và Deployment
- Setup Git repository local
- Tạo .gitignore với rules loại trừ .md files (trừ README.md)
- Commit code theo các nhóm logic:
  - Commit 1: README and Docker configuration
  - Commit 2: Add Entity models (toàn bộ source code)
  - Commit 3: Add gitignore rules
  - Commit 4: Update README documentation
- Push code lên GitHub repository: thiendangg-99/ASPNET-VX24TT8016-dangthanhthien-RecruitmentWebsite

---

## Kết quả đạt được
✅ Database seed data đầy đủ cho demo  
✅ Docker containerization hoàn chỉnh  
✅ Documentation chi tiết và professional  
✅ Đã fix tất cả bugs phát hiện  
✅ Code đã push lên GitHub thành công  
✅ **Dự án hoàn thành 100%**  

---

## Khó khăn gặp phải
- Docker networking giữa ASP.NET và PostgreSQL cần cấu hình chính xác
- Git authentication với repository của người khác cần dùng Personal Access Token
- Seed data phải đảm bảo foreign key constraints không bị vi phạm

---

## Kế hoạch tuần tiếp theo (Optional improvements)
- Thêm email notifications (SendGrid hoặc SMTP)
- Implement forgot password functionality
- Thêm search và filter nâng cao cho job listings
- Improve UI/UX với animations và loading states
- Viết unit tests cho Services layer
- Setup CI/CD pipeline với GitHub Actions

---

## Tổng kết dự án

**Chức năng đã hoàn thành:**
- ✅ 7 chức năng Employee (đăng ký, đăng nhập, duyệt job, xem chi tiết, quản lý CV, ứng tuyển, theo dõi đơn)
- ✅ 3 chức năng Recruiter (quản lý job, quản lý applications, quản lý company)
- ✅ 2 chức năng Admin (dashboard, quản lý users)

**Công nghệ đã áp dụng:**
- ASP.NET Core 9.0 với Razor Pages
- Entity Framework Core 9.0 với PostgreSQL 15
- Repository Pattern + Unit of Work Pattern
- Cookie Authentication + Claims-based Authorization
- BCrypt password hashing
- Docker & Docker Compose
- Bootstrap 5 + Font Awesome

**Metrics:**
- Total commits: 4
- Total files: 160+
- Lines of code: ~8,000+ lines
- Database tables: 8
- API endpoints: 25+

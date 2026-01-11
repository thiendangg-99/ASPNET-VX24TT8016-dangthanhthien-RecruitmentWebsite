# Recruitment Online Website

## Tổng quan dự án

Website tuyển dụng việc làm trực tuyến được xây dựng với ASP.NET Core 9.0, Razor Pages, Entity Framework Core và PostgreSQL.

## Cấu trúc dự án (3-Layer Architecture)

- **RecruitmentOnlineWebsite.Entity**: Chứa các entity classes (User, Company, JobPosting, CV, Application, Major)
- **RecruitmentOnlineWebsite.DAL**: Data Access Layer với Generic Repository, Unit of Work pattern
- **RecruitmentOnlineWebsite.BLL**: Business Logic Layer với DTOs và Services
- **RecruitmentOnlineWebsite**: Web layer với Razor Pages

## Công nghệ sử dụng

- ASP.NET Core 9.0
- Entity Framework Core với Code First
- PostgreSQL Database
- Razor Pages
- Cookie Authentication
- BCrypt cho mật khẩu
- Bootstrap Icons / Font Awesome

## Tính năng theo Role

### Admin

- Xem dashboard với biểu đồ thống kê
- Quản lý tất cả tài khoản (Employee, Recruiter)
- Xem thống kê số lượng job posting và application theo tháng

### Recruiter (Nhà tuyển dụng)

- Đăng tin tuyển dụng
- Quản lý các tin đã đăng (edit, delete, active/inactive)
- Xem và quản lý hồ sơ ứng tuyển
- Thay đổi trạng thái hồ sơ (Pending/Reviewing/Accepted/Rejected)
- Quản lý thông tin công ty và chuyên môn (majors)

### Employee (Người tìm việc)

- Tìm kiếm và filter công việc (theo công ty, level, địa điểm, ngày đăng)
- Xem chi tiết tin tuyển dụng
- Quản lý CV (upload PDF, đặt tên, xóa)
- Ứng tuyển công việc (chọn CV + cover letter)
- Xem lịch sử các hồ sơ đã nộp

## Thiết kế UI

- Màu chủ đạo: Xanh lá (#10b981) và Trắng
- Modern, clean design với gradient
- Responsive layout
- Icons từ Font Awesome
- Smooth transitions và hover effects

## Database Schema

### Entities

1. **User**: Email, Password, FullName, PhoneNumber, Role, CompanyId
2. **Company**: Name, Description, Logo, Address, Website, EmployeeCount
3. **Major**: Name, Description (many-to-many với Company)
4. **CompanyMajor**: Junction table
5. **JobPosting**: Title, Description, Requirements, Salary, Location, Level, Deadline, CompanyId
6. **CV**: Name, FilePath, FileName, UserId
7. **Application**: CoverLetter, Status, JobPostingId, UserId, CVId

### Relationships

- User (Recruiter) -> Company (many-to-one)
- Company <-> Major (many-to-many through CompanyMajor)
- Company -> JobPosting (one-to-many)
- User (Employee) -> CV (one-to-many)
- User (Employee) -> Application (one-to-many)
- JobPosting -> Application (one-to-many)
- CV -> Application (one-to-many)

## Cách chạy dự án

### 1. Khởi động PostgreSQL

```bash
cd docker
docker-compose up -d
```

### 2. Tạo Migration và Update Database

```bash
cd src/RecruitmentOnlineWebsite/RecruitmentOnlineWebsite
dotnet ef migrations add InitialCreate --project ../RecruitmentOnlineWebsite.DAL
dotnet ef database update
```

### 3. Chạy ứng dụng

```bash
dotnet run
```

Truy cập: https://localhost:5001 hoặc http://localhost:5000

## Tài khoản test (sau khi seed data)

Bạn cần tạo tài khoản thủ công hoặc implement SeedData class để tạo:

- Admin: admin@jobhub.com / Admin@123
- Recruiter: recruiter@company.com / Recruiter@123
- Employee: employee@example.com / Employee@123

## Cấu trúc thư mục wwwroot

- `/wwwroot/css/site.css`: Main stylesheet với green theme
- `/wwwroot/js/site.js`: Client-side JavaScript
- `/wwwroot/uploads/cvs/`: Thư mục lưu file CV (cần tạo)
- `/wwwroot/uploads/logos/`: Thư mục lưu logo công ty (cần tạo)

## Pages cần implement thêm

Các pages sau cần được tạo để hoàn thiện:

### Employee Pages

- `/Employee/MyCVs.cshtml`: Quản lý CV
- `/Employee/MyApplications.cshtml`: Xem hồ sơ đã nộp
- `/Employee/ApplyJob.cshtml`: Form ứng tuyển
- `/JobDetail.cshtml`: Chi tiết công việc

### Recruiter Pages

- `/Recruiter/Jobs.cshtml`: Danh sách job postings
- `/Recruiter/CreateJob.cshtml`: Tạo job mới
- `/Recruiter/EditJob.cshtml`: Sửa job
- `/Recruiter/Applications.cshtml`: Danh sách applications
- `/Recruiter/Company.cshtml`: Quản lý công ty

### Admin Pages

- `/Admin/Dashboard.cshtml`: Dashboard với charts
- `/Admin/Users.cshtml`: Quản lý users

## TODO

- [ ] Implement file upload cho CV (PDF)
- [ ] Implement file upload cho Company Logo
- [ ] Tạo SeedData với sample data
- [ ] Thêm validation chi tiết
- [ ] Implement các pages còn thiếu
- [ ] Thêm pagination cho danh sách
- [ ] Implement search functionality
- [ ] Add Chart.js cho admin dashboard
- [ ] Error handling và logging
- [ ] Unit tests

## Các lệnh hữu ích

### Entity Framework

```bash
# Tạo migration mới
dotnet ef migrations add MigrationName --project RecruitmentOnlineWebsite.DAL

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove --project RecruitmentOnlineWebsite.DAL

# Drop database
dotnet ef database drop
```

### Docker

```bash
# Start PostgreSQL
docker-compose up -d

# Stop PostgreSQL
docker-compose down

# View logs
docker-compose logs -f

# Access PostgreSQL CLI
docker exec -it recruitment-postgres psql -U postgres -d recruitmentdb
```

## Dependencies

Tất cả dependencies đã được cấu hình trong các file .csproj:

- Entity Framework Core 9.0.0
- Npgsql.EntityFrameworkCore.PostgreSQL 9.0.0
- BCrypt.Net-Next 4.0.3
- Chart.js 4.4.1 (cho admin charts)

## Notes

- Sử dụng UTC time cho tất cả DateTime
- Password được hash bằng BCrypt
- Cookie authentication với sliding expiration 7 ngày
- Soft delete pattern (IsDeleted flag)
- Generic Repository và Unit of Work pattern
- File uploads cần middleware để xử lý

---

**Developed with ❤️ by JobHub Team**
**Last Updated: January 2026**

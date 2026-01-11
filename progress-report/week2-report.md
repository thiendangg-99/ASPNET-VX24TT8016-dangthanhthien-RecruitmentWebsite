# Week 2 Progress Report

**Sinh viên:** Đặng Thành Thiện  
**MSSV:** 470124090  
**Tuần:** 2 (08/12/2025 - 14/12/2025)  
**Đề tài:** Hệ thống Tuyển dụng trực tuyến

---

## Công việc đã thực hiện

### 1. Setup môi trường development
- Cài đặt .NET 9.0 SDK
- Cài đặt PostgreSQL 15 và pgAdmin
- Setup Docker Desktop
- Cấu hình Visual Studio 2022

### 2. Khởi tạo project structure
- Tạo Solution với 4 projects:
  - RecruitmentOnlineWebsite (Web - Razor Pages)
  - RecruitmentOnlineWebsite.BLL (Business Logic Layer)
  - RecruitmentOnlineWebsite.DAL (Data Access Layer)
  - RecruitmentOnlineWebsite.Entity (Domain Models)
- Cấu hình dependencies giữa các projects

### 3. Implement Entity Models
- Tạo BaseEntity với Id, CreatedAt, UpdatedAt
- Implement 8 Entity classes: User, Company, Major, CompanyMajor, JobPosting, CV, Application
- Định nghĩa Navigation Properties

### 4. Setup Entity Framework Core
- Cài đặt EF Core packages (Npgsql.EntityFrameworkCore.PostgreSQL)
- Tạo ApplicationDbContext với DbSet và configurations
- Tạo Migration đầu tiên: InitialCreate
- Test connection với PostgreSQL

---

## Kết quả đạt được
✅ Setup xong môi trường development  
✅ Project structure hoàn chỉnh với 4 layers  
✅ Entity models đầy đủ với relationships  
✅ Database migration thành công  

---

## Khó khăn gặp phải
- Gặp lỗi connection string với PostgreSQL (đã fix)
- Phải nghiên cứu cách configure many-to-many relationship trong EF Core 9

---

## Kế hoạch tuần tiếp theo
- Implement Repository Pattern cho tất cả entities
- Implement Unit of Work
- Tạo DTOs cho data transfer
- Bắt đầu implement Services layer

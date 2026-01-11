# Week 3 Progress Report

**Sinh viên:** Đặng Thành Thiện  
**MSSV:** 470124090  
**Tuần:** 3 (15/12/2025 - 21/12/2025)  
**Đề tài:** Hệ thống Tuyển dụng trực tuyến

---

## Công việc đã thực hiện

### 1. Implement Data Access Layer
- Tạo IGenericRepository interface với CRUD operations
- Implement GenericRepository với EF Core
- Tạo 6 specific repositories:
  - UserRepository, CompanyRepository, JobPostingRepository
  - CVRepository, ApplicationRepository, MajorRepository
- Implement IUnitOfWork và UnitOfWork class

### 2. Implement Business Logic Layer
- Tạo 7 DTOs: UserDto, CompanyDto, JobPostingDto, CVDto, ApplicationDto, MajorDto, DashboardStatsDto
- Implement 8 Services với interfaces:
  - AuthService: Register, Login, Logout
  - UserService: CRUD users, toggle active
  - CompanyService: CRUD company info
  - JobPostingService: CRUD job postings
  - CVService: Upload, Download, Delete CV
  - ApplicationService: Apply job, manage applications
  - MajorService: Get all majors
  - DashboardService: Get statistics

### 3. Implement Authentication & Authorization
- Cấu hình Cookie Authentication
- Implement BCrypt password hashing
- Tạo Claims-based authorization với 3 roles: Admin, Recruiter, Employee
- Setup authorization policies

---

## Kết quả đạt được
✅ Repository Pattern và Unit of Work hoàn chỉnh  
✅ 8 Services với đầy đủ business logic  
✅ Authentication & Authorization hoạt động tốt  
✅ DTOs mapping chính xác  

---

## Khó khăn gặp phải
- Phải nghiên cứu cách hash password với BCrypt
- Cấu hình Claims cho Cookie Authentication phức tạp
- Transaction management với Unit of Work cần test kỹ

---

## Kế hoạch tuần tiếp theo
- Implement Razor Pages cho Employee features
- Tạo layout và navigation
- Implement Register, Login, Logout pages
- Implement Job listing và Job detail pages

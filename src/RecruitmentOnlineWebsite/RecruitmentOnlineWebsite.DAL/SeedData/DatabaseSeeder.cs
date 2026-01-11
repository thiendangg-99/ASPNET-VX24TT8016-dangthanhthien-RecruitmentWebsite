using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.SeedData;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Ensure database is created
        await context.Database.MigrateAsync();

        // Check if data already exists
        if (await context.Users.AnyAsync())
        {
            Console.WriteLine("Database already seeded!");
            return;
        }

        Console.WriteLine("Seeding database...");

        // Seed Majors
        var majors = new List<Major>
        {
            new Major
            {
                Name = "Công nghệ thông tin",
                Description = "IT, phần mềm, lập trình",
                CreatedAt = DateTime.UtcNow
            },
            new Major
            {
                Name = "Kinh doanh",
                Description = "Marketing, bán hàng, thương mại",
                CreatedAt = DateTime.UtcNow
            },
            new Major
            {
                Name = "Kế toán",
                Description = "Tài chính, kế toán, kiểm toán",
                CreatedAt = DateTime.UtcNow
            },
            new Major
            {
                Name = "Nhân sự",
                Description = "Quản lý nhân sự, tuyển dụng",
                CreatedAt = DateTime.UtcNow
            },
            new Major
            {
                Name = "Thiết kế",
                Description = "Thiết kế đồ họa, UI/UX",
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.Majors.AddRangeAsync(majors);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Seeded {majors.Count} majors");

        // Seed Companies
        var companies = new List<Company>
        {
            new Company
            {
                Name = "Công ty ABC Tech",
                Description = "Công ty công nghệ hàng đầu Việt Nam, chuyên phát triển phần mềm và giải pháp số",
                Address = "Tầng 10, Tòa nhà FPT, Phố Duy Tân, Cầu Giấy, Hà Nội",
                Website = "https://abctech.vn",
                EmployeeCount = "51-200",
                CreatedAt = DateTime.UtcNow
            },
            new Company
            {
                Name = "VietSoftware Solutions",
                Description = "Chuyên outsourcing và tư vấn giải pháp công nghệ cho doanh nghiệp",
                Address = "Quận 1, TP. Hồ Chí Minh",
                Website = "https://vietsoftware.com",
                EmployeeCount = "51-200",
                CreatedAt = DateTime.UtcNow
            },
            new Company
            {
                Name = "Digital Marketing Pro",
                Description = "Công ty marketing số và quảng cáo trực tuyến",
                Address = "Quận 3, TP. Hồ Chí Minh",
                Website = "https://digitalmarketingpro.vn",
                EmployeeCount = "1-50",
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.Companies.AddRangeAsync(companies);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Seeded {companies.Count} companies");

        // Link Companies with Majors
        var companyMajors = new List<CompanyMajor>
        {
            new CompanyMajor { CompanyId = companies[0].Id, MajorId = majors[0].Id }, // ABC Tech - IT
            new CompanyMajor { CompanyId = companies[1].Id, MajorId = majors[0].Id }, // VietSoftware - IT
            new CompanyMajor { CompanyId = companies[2].Id, MajorId = majors[1].Id }, // Digital Marketing - Business
        };
        await context.CompanyMajors.AddRangeAsync(companyMajors);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Linked companies with majors");

        // Seed Users (Password for all: Admin@123, Recruiter@123, Employee@123)
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");

        var users = new List<User>
        {
            // Admin
            new User
            {
                Email = "admin@jobhub.com",
                PasswordHash = passwordHash,
                FullName = "Admin System",
                PhoneNumber = "0123456789",
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            // Recruiters
            new User
            {
                Email = "recruiter@abctech.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Recruiter@123"),
                FullName = "Nguyễn Văn Tuyển",
                PhoneNumber = "0987654321",
                Role = "Recruiter",
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Email = "recruiter@vietsoftware.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Recruiter@123"),
                FullName = "Trần Thị Hương",
                PhoneNumber = "0976543210",
                Role = "Recruiter",
                CompanyId = companies[1].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            // Employees
            new User
            {
                Email = "employee1@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                FullName = "Nguyễn Văn An",
                PhoneNumber = "0912345678",
                Role = "Employee",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Email = "employee2@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                FullName = "Phạm Thị Bình",
                PhoneNumber = "0923456789",
                Role = "Employee",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Seeded {users.Count} users");

        // Seed Job Postings
        var jobPostings = new List<JobPosting>
        {
            new JobPosting
            {
                Title = "Senior Backend Developer (.NET)",
                Description = "Chúng tôi đang tìm kiếm Senior Backend Developer có kinh nghiệm với .NET Core và PostgreSQL. Bạn sẽ làm việc trong môi trường chuyên nghiệp, với team đầy năng lực và cơ hội thăng tiến rõ ràng.\n\nQuyền lợi:\n- Mức lương hấp dẫn, thưởng theo dự án\n- Làm việc trong môi trường năng động\n- Được đào tạo và nâng cao kỹ năng\n- Cơ hội thăng tiến lên Team Lead",
                Requirements = "- Tối thiểu 3 năm kinh nghiệm với .NET Core/C#\n- Thành thạo SQL, PostgreSQL hoặc SQL Server\n- Kinh nghiệm với RESTful API, Microservices\n- Hiểu biết về Design Patterns và Clean Architecture\n- Có khả năng làm việc nhóm tốt\n- Ưu tiên có kinh nghiệm với Docker, Kubernetes",
                Salary = "2000-3000 USD",
                Location = "Hà Nội",
                Level = "Senior",
                Deadline = DateTime.UtcNow.AddDays(30),
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new JobPosting
            {
                Title = "Frontend Developer (React/TypeScript)",
                Description = "Tìm kiếm Frontend Developer có kinh nghiệm với React và TypeScript. Team trẻ, năng động với nhiều dự án thú vị và công nghệ mới.\n\nQuyền lợi:\n- Lương tháng 13, 14\n- Thưởng dự án\n- Du lịch công ty hàng năm\n- Bảo hiểm đầy đủ",
                Requirements = "- 2+ năm kinh nghiệm với React\n- Thành thạo TypeScript, HTML5, CSS3\n- Hiểu biết về Redux, Context API\n- Có kinh nghiệm với responsive design\n- Hiểu biết về UX/UI là một lợi thế\n- Có khả năng làm việc độc lập và teamwork",
                Salary = "1500-2500 USD",
                Location = "Hà Nội",
                Level = "Mid",
                Deadline = DateTime.UtcNow.AddDays(45),
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new JobPosting
            {
                Title = "Junior Developer",
                Description = "Cơ hội tuyệt vời cho các bạn sinh viên mới ra trường hoặc có ít kinh nghiệm. Bạn sẽ được đào tạo và hướng dẫn trực tiếp bởi các senior developers giàu kinh nghiệm.\n\nĐây là môi trường lý tưởng để phát triển sự nghiệp!",
                Requirements = "- Tốt nghiệp ngành CNTT hoặc liên quan\n- Yêu thích lập trình và công nghệ\n- Có kiến thức cơ bản về OOP\n- Biết ít nhất 1 ngôn ngữ: C#, Java, hoặc JavaScript\n- Chăm chỉ, ham học hỏi\n- Tinh thần trách nhiệm cao",
                Salary = "500-800 USD",
                Location = "Hà Nội",
                Level = "Junior",
                Deadline = DateTime.UtcNow.AddDays(60),
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new JobPosting
            {
                Title = "Full Stack Developer",
                Description = "Tuyển dụng Full Stack Developer có khả năng làm việc với cả Backend và Frontend. Dự án outsourcing cho khách hàng Nhật Bản.",
                Requirements = "- 2+ năm kinh nghiệm Full Stack\n- Backend: Node.js hoặc .NET Core\n- Frontend: React hoặc Vue.js\n- Database: MongoDB, PostgreSQL\n- Có khả năng đọc hiểu tiếng Anh tốt\n- Ưu tiên biết tiếng Nhật N3 trở lên",
                Salary = "1800-2800 USD",
                Location = "TP. Hồ Chí Minh",
                Level = "Mid",
                Deadline = DateTime.UtcNow.AddDays(40),
                CompanyId = companies[1].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new JobPosting
            {
                Title = "Digital Marketing Manager",
                Description = "Tìm kiếm Digital Marketing Manager điều hành các chiến dịch marketing online và quản lý team.",
                Requirements = "- 3+ năm kinh nghiệm Digital Marketing\n- Thành thạo Facebook Ads, Google Ads\n- Có kinh nghiệm quản lý team\n- Kỹ năng phân tích dữ liệu tốt\n- Khả năng lập kế hoạch và triển khai chiến dịch",
                Salary = "1500-2500 USD",
                Location = "TP. Hồ Chí Minh",
                Level = "Senior",
                Deadline = DateTime.UtcNow.AddDays(25),
                CompanyId = companies[2].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new JobPosting
            {
                Title = "Content Marketing Specialist",
                Description = "Tuyển dụng Chuyên viên Content Marketing sáng tạo nội dung cho các nền tảng digital.",
                Requirements = "- 1-2 năm kinh nghiệm Content Marketing\n- Kỹ năng viết content tốt\n- Hiểu biết về SEO\n- Có khả năng làm việc với các công cụ thiết kế cơ bản\n- Sáng tạo và yêu thích viết lách",
                Salary = "800-1200 USD",
                Location = "TP. Hồ Chí Minh",
                Level = "Junior",
                Deadline = DateTime.UtcNow.AddDays(35),
                CompanyId = companies[2].Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.JobPostings.AddRangeAsync(jobPostings);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Seeded {jobPostings.Count} job postings");

        // Seed CVs for employees
        var cvs = new List<CV>
        {
            new CV
            {
                Name = "CV Backend Developer - Nguyễn Văn An",
                FileName = "cv_nguyen_van_an_backend.pdf",
                FilePath = "/uploads/cvs/sample_cv_1.pdf",
                UserId = users[3].Id, // employee1
                CreatedAt = DateTime.UtcNow
            },
            new CV
            {
                Name = "CV Frontend Developer - Nguyễn Văn An",
                FileName = "cv_nguyen_van_an_frontend.pdf",
                FilePath = "/uploads/cvs/sample_cv_2.pdf",
                UserId = users[3].Id, // employee1
                CreatedAt = DateTime.UtcNow
            },
            new CV
            {
                Name = "CV Marketing - Phạm Thị Bình",
                FileName = "cv_pham_thi_binh_marketing.pdf",
                FilePath = "/uploads/cvs/sample_cv_3.pdf",
                UserId = users[4].Id, // employee2
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.CVs.AddRangeAsync(cvs);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Seeded {cvs.Count} CVs");

        // Seed Applications
        var applications = new List<Application>
        {
            new Application
            {
                CoverLetter = "Kính gửi Quý công ty,\n\nTôi là Nguyễn Văn An, có 3 năm kinh nghiệm làm Backend Developer. Tôi rất quan tâm đến vị trí Senior Backend Developer tại công ty. Với kinh nghiệm làm việc với .NET Core và PostgreSQL, tôi tin rằng mình có thể đóng góp tích cực cho team.\n\nMong được hợp tác cùng Quý công ty.",
                Status = "Reviewing",
                JobPostingId = jobPostings[0].Id,
                UserId = users[3].Id,
                CVId = cvs[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Application
            {
                CoverLetter = "Kính gửi Quý công ty,\n\nTôi muốn ứng tuyển vào vị trí Frontend Developer. Tôi có 2 năm kinh nghiệm với React và TypeScript. Rất mong được làm việc trong môi trường chuyên nghiệp của công ty.",
                Status = "Pending",
                JobPostingId = jobPostings[1].Id,
                UserId = users[3].Id,
                CVId = cvs[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Application
            {
                CoverLetter = "Xin chào,\n\nTôi là Phạm Thị Bình, có kinh nghiệm trong lĩnh vực marketing. Tôi rất quan tâm đến vị trí Content Marketing tại công ty và mong muốn được đóng góp vào sự phát triển của team.",
                Status = "Accepted",
                JobPostingId = jobPostings[5].Id,
                UserId = users[4].Id,
                CVId = cvs[2].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            }
        };
        await context.Applications.AddRangeAsync(applications);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ Seeded {applications.Count} applications");

        Console.WriteLine("\n✅ Database seeding completed successfully!");
        Console.WriteLine("\n📧 Test Accounts:");
        Console.WriteLine("   Admin:     admin@jobhub.com / Admin@123");
        Console.WriteLine("   Recruiter: recruiter@abctech.com / Recruiter@123");
        Console.WriteLine("   Recruiter: recruiter@vietsoftware.com / Recruiter@123");
        Console.WriteLine("   Employee:  employee1@gmail.com / Employee@123");
        Console.WriteLine("   Employee:  employee2@gmail.com / Employee@123");
    }
}

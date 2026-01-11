namespace RecruitmentOnlineWebsite.BLL.DTOs;

public class CompanyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? EmployeeCount { get; set; }
    public List<MajorDto> Majors { get; set; } = new();
    public List<int> MajorIds { get; set; } = new();
}

public class CreateCompanyDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? EmployeeCount { get; set; }
    public List<int> MajorIds { get; set; } = new();
}

public class UpdateCompanyDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? EmployeeCount { get; set; }
    public List<int> MajorIds { get; set; } = new();
}

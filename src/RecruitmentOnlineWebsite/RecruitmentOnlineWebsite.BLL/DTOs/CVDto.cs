namespace RecruitmentOnlineWebsite.BLL.DTOs;

public class CVDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
}

public class CreateCVDto
{
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int UserId { get; set; }
}

public class UpdateCVDto
{
    public string Name { get; set; } = string.Empty;
}

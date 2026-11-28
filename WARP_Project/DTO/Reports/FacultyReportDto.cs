namespace WARP_Project.DTO.Reports;

public class FacultyReportDto
{
    public string ReportNumber { get; set; } = string.Empty;
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;

    public int TotalTeachers { get; set; }
    public int TotalStudents { get; set; }
    public int TotalArticles { get; set; }
    public int TotalStudentsViewed { get; set; }

    public List<TeacherArticlesStatsDto> TeacherStats { get; set; } = [];
    public List<ArticleViewsStatsDto> ArticleStats { get; set; } = [];
}

public class TeacherArticlesStatsDto
{
    public int TeacherId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int ArticlesCount { get; set; }
    public int StudentsViewedCount { get; set; }
}

public class ArticleViewsStatsDto
{
    public int NoteId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public int StudentsViewedCount { get; set; }
}

public class RecordArticleViewRequest
{
    public int StudentId { get; set; }
}

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.Reports;
using WARP_Project.Services.Context;

namespace WARP_Project.Services;

public class Reports : IRaport
{
    private const string ReportsFolderName = "ReportsDirectory";
    private const string ViewsFileName = "article-views.json";

    private const string InkPrimary = "#18181B";
    private const string InkSecondary = "#52525B";
    private const string InkMuted = "#71717A";
    private const string BgSubtle = "#F6F7F9";
    private const string BorderLight = "#E4E4E7";

    private const string TeacherAccent = "#E11D48";
    private const string TeacherBgSoft = "#FFF1F2";
    private const string StudentAccent = "#059669";
    private const string StudentBgSoft = "#ECFDF5";

    private static readonly object ViewsLock = new();
    private static Dictionary<int, HashSet<int>>? _viewsByNoteId;

    private readonly DataBaseContext _context;

    public Reports(DataBaseContext context)
    {
        _context = context;
    }

    private static string GetReportsFolderPath() =>
        Path.Combine(Directory.GetCurrentDirectory(), ReportsFolderName);

    private static string GetViewsFilePath() =>
        Path.Combine(GetReportsFolderPath(), ViewsFileName);

    public void CreateDirectory()
    {
        Directory.CreateDirectory(GetReportsFolderPath());
    }

    public async Task<int?> RecordArticleViewAsync(int noteId, int studentId)
    {
        var noteExists = await _context.Notes.AnyAsync(n => n.Id == noteId);
        if (!noteExists) return null;

        var studentExists = await _context.Students.AnyAsync(s => s.Student_Id == studentId);
        if (!studentExists) return null;

        lock (ViewsLock)
        {
            var store = LoadViewsStoreUnsafe();
            if (!store.TryGetValue(noteId, out var viewers))
            {
                viewers = [];
                store[noteId] = viewers;
            }

            viewers.Add(studentId);
            SaveViewsStoreUnsafe(store);
            return viewers.Count;
        }
    }

    public async Task<FacultyReportDto> BuildReportAsync()
    {
        var teachers = await _context.Teachers.AsNoTracking().ToListAsync();
        var studentsCount = await _context.Students.AsNoTracking().CountAsync();
        var notes = await _context.Notes.AsNoTracking().ToListAsync();

        var viewsSnapshot = GetViewsSnapshot();
        var nowUtc = DateTime.UtcNow;

        var teacherNameById = teachers.ToDictionary(
            t => t.Teacher_Id,
            t => BuildTeacherFullName(t.Teacher_Name, t.Teacher_Subname, t.Teacher_Email));

        var notesByTeacher = notes
            .GroupBy(n => n.Teacher_Id)
            .ToDictionary(g => g.Key, g => g.ToList());

        var teacherStats = teachers
            .Select(t =>
            {
                notesByTeacher.TryGetValue(t.Teacher_Id, out var teacherNotes);
                teacherNotes ??= [];

                var uniqueStudentsViewed = teacherNotes
                    .SelectMany(n => viewsSnapshot.TryGetValue(n.Id, out var viewers) ? viewers : [])
                    .Distinct()
                    .Count();

                return new TeacherArticlesStatsDto
                {
                    TeacherId = t.Teacher_Id,
                    FullName = teacherNameById[t.Teacher_Id],
                    Email = t.Teacher_Email,
                    ArticlesCount = teacherNotes.Count,
                    StudentsViewedCount = uniqueStudentsViewed
                };
            })
            .OrderByDescending(t => t.ArticlesCount)
            .ThenByDescending(t => t.StudentsViewedCount)
            .ToList();

        var articleStats = notes
            .Select(n => new ArticleViewsStatsDto
            {
                NoteId = n.Id,
                Title = n.Note_Title,
                TeacherName = teacherNameById.TryGetValue(n.Teacher_Id, out var name)
                    ? name
                    : $"Teacher #{n.Teacher_Id}",
                StudentsViewedCount = viewsSnapshot.TryGetValue(n.Id, out var viewers)
                    ? viewers.Count
                    : 0
            })
            .OrderByDescending(a => a.StudentsViewedCount)
            .ThenBy(a => a.NoteId)
            .ToList();

        var totalStudentsViewed = notes
            .SelectMany(n => viewsSnapshot.TryGetValue(n.Id, out var viewers) ? viewers : [])
            .Distinct()
            .Count();

        return new FacultyReportDto
        {
            ReportNumber = $"REP-{nowUtc:yyyyMMdd-HHmmss}",
            GeneratedAtUtc = nowUtc,
            TotalTeachers = teachers.Count,
            TotalStudents = studentsCount,
            TotalArticles = notes.Count,
            TotalStudentsViewed = totalStudentsViewed,
            TeacherStats = teacherStats,
            ArticleStats = articleStats
        };
    }

    public IDocument CreateDocument(FacultyReportDto model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(InkPrimary));

                page.Header().Element(c => ComposeHeader(c, model));
                page.Content().PaddingVertical(14).Element(c => ComposeContent(c, model));
                page.Footer().Element(ComposeFooter);
            });
        });
    }

    public byte[] GeneratePdfBytes(FacultyReportDto model)
    {
        var document = CreateDocument(model);
        return document.GeneratePdf();
    }

    public string SavePdfToDirectory(FacultyReportDto model)
    {
        ArgumentNullException.ThrowIfNull(model);

        CreateDirectory();
        var document = CreateDocument(model);

        var filePath = Path.Combine(
            GetReportsFolderPath(),
            $"report-{model.GeneratedAtUtc:yyyyMMdd-HHmmss}.pdf");

        document.GeneratePdf(filePath);
        return filePath;
    }

    private static string BuildTeacherFullName(string name, string subname, string email)
    {
        var fullName = string.Join(" ", new[] { name, subname }.Where(s => !string.IsNullOrWhiteSpace(s)));
        return string.IsNullOrWhiteSpace(fullName) ? email : fullName;
    }

    private static Dictionary<int, HashSet<int>> GetViewsSnapshot()
    {
        lock (ViewsLock)
        {
            var store = LoadViewsStoreUnsafe();
            return store.ToDictionary(kvp => kvp.Key, kvp => new HashSet<int>(kvp.Value));
        }
    }

    private static Dictionary<int, HashSet<int>> LoadViewsStoreUnsafe()
    {
        if (_viewsByNoteId != null)
        {
            return _viewsByNoteId;
        }

        _viewsByNoteId = new Dictionary<int, HashSet<int>>();
        var filePath = GetViewsFilePath();
        if (!File.Exists(filePath))
        {
            return _viewsByNoteId;
        }

        try
        {
            var json = File.ReadAllText(filePath);
            var raw = JsonSerializer.Deserialize<Dictionary<int, List<int>>>(json);
            if (raw != null)
            {
                foreach (var (noteId, studentIds) in raw)
                {
                    _viewsByNoteId[noteId] = [.. studentIds];
                }
            }
        }
        catch
        {
            _viewsByNoteId = new Dictionary<int, HashSet<int>>();
        }

        return _viewsByNoteId;
    }

    private static void SaveViewsStoreUnsafe(Dictionary<int, HashSet<int>> store)
    {
        Directory.CreateDirectory(GetReportsFolderPath());
        var serializable = store.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.OrderBy(id => id).ToList());
        var json = JsonSerializer.Serialize(serializable, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(GetViewsFilePath(), json);
    }

    private static void ComposeHeader(IContainer container, FacultyReportDto model)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Row(brand =>
                {
                    brand.AutoItem()
                        .Width(26).Height(26)
                        .Background(InkPrimary)
                        .AlignCenter().AlignMiddle()
                        .Text("F").FontColor(Colors.White).Bold().FontSize(13);

                    brand.RelativeItem().PaddingLeft(8).Column(t =>
                    {
                        t.Item().Text("FACULTY ACADEMIC PORTAL")
                            .FontSize(8).SemiBold().FontColor(InkMuted);
                        t.Item().Text("Faculty Activity Report")
                            .FontSize(14).Bold().FontColor(InkPrimary);
                    });
                });

                row.ConstantItem(160).AlignRight().Column(right =>
                {
                    right.Item().AlignRight().Text($"Report: {model.ReportNumber}")
                        .FontSize(8.5f).SemiBold().FontColor(InkPrimary);
                    right.Item().AlignRight().Text($"Date: {model.GeneratedAtUtc:dd.MM.yyyy HH:mm} UTC")
                        .FontSize(8).FontColor(InkMuted);
                });
            });

            col.Item().PaddingTop(10).LineHorizontal(1.5f).LineColor(InkPrimary);
        });
    }

    private static void ComposeContent(IContainer container, FacultyReportDto model)
    {
        container.Column(col =>
        {
            col.Spacing(16);

            col.Item().Element(c => ComposeKpiRow(c, model));

            col.Item().Column(section =>
            {
                section.Spacing(6);
                section.Item().Text("Articles per Teacher")
                    .FontSize(11.5f).Bold().FontColor(InkPrimary);
                section.Item().Element(c => ComposeTeachersTable(c, model));
            });

            col.Item().Column(section =>
            {
                section.Spacing(6);
                section.Item().Text("Article Views by Students")
                    .FontSize(11.5f).Bold().FontColor(InkPrimary);
                section.Item().Element(c => ComposeArticlesTable(c, model));
            });
        });
    }

    private static void ComposeKpiRow(IContainer container, FacultyReportDto model)
    {
        container.Row(row =>
        {
            row.Spacing(10);

            row.RelativeItem().Element(c => KpiCard(
                c, "Teachers", model.TotalTeachers.ToString(),
                "total teachers", TeacherAccent, TeacherBgSoft));

            row.RelativeItem().Element(c => KpiCard(
                c, "Students", model.TotalStudents.ToString(),
                "total students", StudentAccent, StudentBgSoft));

            row.RelativeItem().Element(c => KpiCard(
                c, "Articles", model.TotalArticles.ToString(),
                "published by teachers", InkPrimary, BgSubtle));

            row.RelativeItem().Element(c => KpiCard(
                c, "Students Viewed", model.TotalStudentsViewed.ToString(),
                "unique students viewed articles", InkSecondary, BgSubtle));
        });
    }

    private static void KpiCard(
        IContainer container,
        string label,
        string value,
        string subtitle,
        string accentHex,
        string softBgHex)
    {
        container
            .Border(1).BorderColor(BorderLight)
            .Background(Colors.White)
            .Column(col =>
            {
                col.Item().Height(3.5f).Background(accentHex);
                col.Item().Background(softBgHex).Padding(10).Column(body =>
                {
                    body.Item().Text(label).FontSize(8).SemiBold().FontColor(InkSecondary);
                    body.Item().PaddingTop(2).Text(value).FontSize(20).Bold().FontColor(InkPrimary);
                    body.Item().PaddingTop(2).Text(subtitle).FontSize(7.5f).FontColor(InkMuted);
                });
            });
    }

    private static void ComposeTeachersTable(IContainer container, FacultyReportDto model)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(28);
                columns.RelativeColumn(3.5f);
                columns.ConstantColumn(90);
                columns.ConstantColumn(110);
            });

            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).Text("#");
                header.Cell().Element(HeaderCell).Text("Teacher");
                header.Cell().Element(HeaderCell).AlignRight().Text("Articles");
                header.Cell().Element(HeaderCell).AlignRight().Text("Students Viewed");
            });

            if (model.TeacherStats.Count == 0)
            {
                table.Cell().ColumnSpan(4).Element(c => DataCell(c, "#FFFFFF"))
                    .AlignCenter()
                    .Text("No teachers found")
                    .FontColor(InkMuted);
            }
            else
            {
                for (var i = 0; i < model.TeacherStats.Count; i++)
                {
                    var item = model.TeacherStats[i];
                    var rowBg = i % 2 == 1 ? BgSubtle : "#FFFFFF";

                    table.Cell().Element(c => DataCell(c, rowBg)).Text($"{i + 1}").FontColor(InkMuted);

                    table.Cell().Element(c => DataCell(c, rowBg)).Column(c =>
                    {
                        c.Item().Text(item.FullName).SemiBold().FontColor(InkPrimary);
                        c.Item().Text(item.Email).FontSize(7.5f).FontColor(InkMuted);
                    });

                    table.Cell().Element(c => DataCell(c, rowBg)).AlignRight()
                        .Text(item.ArticlesCount.ToString()).SemiBold().FontColor(TeacherAccent);

                    table.Cell().Element(c => DataCell(c, rowBg)).AlignRight()
                        .Text(item.StudentsViewedCount.ToString()).SemiBold().FontColor(StudentAccent);
                }
            }

            table.Cell().ColumnSpan(2).Element(TotalCell)
                .Text($"TOTAL ({model.TotalTeachers} teachers)");
            table.Cell().Element(TotalCell).AlignRight()
                .Text(model.TotalArticles.ToString());
            table.Cell().Element(TotalCell).AlignRight()
                .Text(model.TotalStudentsViewed.ToString());
        });
    }

    private static void ComposeArticlesTable(IContainer container, FacultyReportDto model)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(28);
                columns.RelativeColumn(3.0f);
                columns.RelativeColumn(2.0f);
                columns.ConstantColumn(110);
            });

            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).Text("#");
                header.Cell().Element(HeaderCell).Text("Article");
                header.Cell().Element(HeaderCell).Text("Teacher");
                header.Cell().Element(HeaderCell).AlignRight().Text("Students Viewed");
            });

            if (model.ArticleStats.Count == 0)
            {
                table.Cell().ColumnSpan(4).Element(c => DataCell(c, "#FFFFFF"))
                    .AlignCenter()
                    .Text("No articles published yet")
                    .FontColor(InkMuted);
            }
            else
            {
                for (var i = 0; i < model.ArticleStats.Count; i++)
                {
                    var item = model.ArticleStats[i];
                    var rowBg = i % 2 == 1 ? BgSubtle : "#FFFFFF";

                    table.Cell().Element(c => DataCell(c, rowBg)).Text($"{i + 1}").FontColor(InkMuted);
                    table.Cell().Element(c => DataCell(c, rowBg)).Text(item.Title).SemiBold().FontColor(InkPrimary);
                    table.Cell().Element(c => DataCell(c, rowBg)).Text(item.TeacherName).FontColor(InkSecondary);
                    table.Cell().Element(c => DataCell(c, rowBg)).AlignRight()
                        .Text(item.StudentsViewedCount.ToString()).SemiBold().FontColor(StudentAccent);
                }
            }

            table.Cell().ColumnSpan(3).Element(TotalCell)
                .Text($"TOTAL ({model.TotalArticles} articles)");
            table.Cell().Element(TotalCell).AlignRight()
                .Text(model.ArticleStats.Sum(a => a.StudentsViewedCount).ToString());
        });
    }

    private static void ComposeFooter(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().LineHorizontal(0.75f).LineColor(BorderLight);
            col.Item().PaddingTop(6).Row(row =>
            {
                row.RelativeItem().Text("Faculty Academic Portal • Generated with QuestPDF")
                    .FontSize(8).FontColor(InkMuted);

                row.AutoItem().Text(text =>
                {
                    text.Span("Page ").FontSize(8).FontColor(InkMuted);
                    text.CurrentPageNumber().FontSize(8).SemiBold().FontColor(InkPrimary);
                    text.Span(" of ").FontSize(8).FontColor(InkMuted);
                    text.TotalPages().FontSize(8).SemiBold().FontColor(InkPrimary);
                });
            });
        });
    }

    private static IContainer HeaderCell(IContainer container) =>
        container
            .Background(InkPrimary)
            .PaddingVertical(7)
            .PaddingHorizontal(6)
            .DefaultTextStyle(x => x.FontColor(Colors.White).FontSize(8.5f).SemiBold());

    private static IContainer DataCell(IContainer container, string bgHex) =>
        container
            .Background(bgHex)
            .BorderBottom(0.5f).BorderColor(BorderLight)
            .PaddingVertical(6)
            .PaddingHorizontal(6);

    private static IContainer TotalCell(IContainer container) =>
        container
            .Background(BgSubtle)
            .BorderTop(1.2f).BorderColor(InkPrimary)
            .PaddingVertical(7)
            .PaddingHorizontal(6)
            .DefaultTextStyle(x => x.FontSize(8.5f).Bold().FontColor(InkPrimary));
}

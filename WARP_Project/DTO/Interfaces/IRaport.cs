using QuestPDF.Infrastructure;
using WARP_Project.DTO.Reports;

namespace WARP_Project.DTO.Interfaces;

public interface IRaport
{
    void CreateDirectory();
    Task<FacultyReportDto> BuildReportAsync();
    Task<int?> RecordArticleViewAsync(int noteId, int studentId);
    IDocument CreateDocument(FacultyReportDto model);
    byte[] GeneratePdfBytes(FacultyReportDto model);
    string SavePdfToDirectory(FacultyReportDto model);
}

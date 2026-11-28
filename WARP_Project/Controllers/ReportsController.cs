using Microsoft.AspNetCore.Mvc;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.Reports;

namespace WARP_Project.Controllers;

[Route("/Reports")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IRaport _reportService;

    public ReportsController(IRaport reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<FacultyReportDto>> GetSummary()
    {
        try
        {
            var report = await _reportService.BuildReportAsync();
            return Ok(report);
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("faculty-pdf")]
    public async Task<IActionResult> GetFacultyPdf()
    {
        try
        {
            var report = await _reportService.BuildReportAsync();
            var pdfBytes = _reportService.GeneratePdfBytes(report);
            var fileName = $"faculty-report-{report.GeneratedAtUtc:yyyyMMdd-HHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpPost("faculty-pdf/save")]
    public async Task<IActionResult> SaveFacultyPdf()
    {
        try
        {
            var report = await _reportService.BuildReportAsync();
            var filePath = _reportService.SavePdfToDirectory(report);
            return Ok(new { filePath, report });
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpPost("articles/{noteId:int}/view")]
    public async Task<IActionResult> RecordArticleView(int noteId, [FromBody] RecordArticleViewRequest request)
    {
        if (request.StudentId <= 0)
        {
            return BadRequest(new { message = "StudentId must be greater than 0." });
        }

        try
        {
            var viewersCount = await _reportService.RecordArticleViewAsync(noteId, request.StudentId);
            if (viewersCount == null)
            {
                return NotFound(new { message = "Article or student not found." });
            }

            return Ok(new
            {
                noteId,
                studentId = request.StudentId,
                studentsViewedCount = viewersCount.Value
            });
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }
}

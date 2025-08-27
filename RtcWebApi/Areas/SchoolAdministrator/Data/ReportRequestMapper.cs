using RtcWebApi.Areas.SchoolAdministrator.Models;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public static class ReportRequestMapper
    {
        // Map from entity to DTO
        public static ReportRequestDto ToDto(this ReportRequest reportRequest)
        {
            if (reportRequest == null) return null!;

            return new ReportRequestDto
            {
                ReportRequestId = reportRequest.ReportRequestId,
                RequestedById = reportRequest.RequestedById,
                Type = reportRequest.Type,
                CourseId = reportRequest.Course?.Id,
                CourseName = reportRequest.Course?.Name, // assuming Course has Name property
                RequestedAt = reportRequest.RequestedAt,
                Status = reportRequest.Status,
                OutputPath = reportRequest.OutputPath
            };
        }

        // Map from DTO to entity
        public static ReportRequest ToEntity(this ReportRequestDto dto, Course? course = null)
        {
            if (dto == null) return null!;

            return new ReportRequest
            {
                ReportRequestId = dto.ReportRequestId,
                RequestedById = dto.RequestedById,
                Type = dto.Type,
                Course = course, // pass Course entity if available
                RequestedAt = dto.RequestedAt,
                Status = dto.Status,
                OutputPath = dto.OutputPath
            };
        }
    }
}

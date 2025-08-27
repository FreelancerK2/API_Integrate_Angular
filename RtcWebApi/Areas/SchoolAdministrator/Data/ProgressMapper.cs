using RtcWebApi.Areas.SchoolAdministrator.Models;
namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public static class ProgressMapper
    {
        // Map from entity to DTO
        public static ProgressDto ToDto(this Progress progress)
        {
            if (progress == null) return null!;

            return new ProgressDto
            {
                Id = progress.Id,
                UserId = progress.UserId,
                ActivityId = progress.ActivityId,
                Completed = progress.Completed,
                CompletedAt = progress.CompletedAt,
                Activity = progress.Activity != null ? progress.Activity.ToDto() : null
            };
        }

        // Map from DTO to entity
        public static Progress ToEntity(this ProgressDto dto)
        {
            if (dto == null) return null!;

            return new Progress
            {
                Id = dto.Id,
                UserId = dto.UserId,
                ActivityId = dto.ActivityId,
                Completed = dto.Completed,
                CompletedAt = dto.CompletedAt
                // Usually Activity is not mapped here directly; handled by EF navigation
            };
        }
    }
}

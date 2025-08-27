using RtcWebApi.Areas.SchoolAdministrator.Models;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public static class InvitationMapper
    {
        // Map Invitation entity to DTO
        public static InvitationDto ToDto(Invitation invitation)
        {
            if (invitation == null) return null!;

            return new InvitationDto
            {
                InvitationId = invitation.InvitationId,
                Email = invitation.Email,
                Role = invitation.Role,
                CourseId = invitation.Course != null ? invitation.Course.Id : 0, // Assuming Course has CourseId
                Token = invitation.Token,
                SentAt = invitation.SentAt,
                Accepted = invitation.Accepted,
                AcceptedAt = invitation.AcceptedAt
            };
        }

        // Map DTO to Invitation entity
        public static Invitation ToEntity(InvitationDto dto, Course course)
        {
            if (dto == null) return null!;

            return new Invitation
            {
                InvitationId = dto.InvitationId,
                Email = dto.Email,
                Role = dto.Role,
                Course = course, // Course entity must be provided
                Token = dto.Token,
                SentAt = dto.SentAt,
                Accepted = dto.Accepted,
                AcceptedAt = dto.AcceptedAt
            };
        }
    }
}

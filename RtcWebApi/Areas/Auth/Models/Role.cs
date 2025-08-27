using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace RtcWebApi.Areas.Auth.Models
{
    public class Role : IdentityRole<int>
    {
        // Remove the custom Users collection as Identity framework handles this
        // through IdentityUserRole entity
    }
}

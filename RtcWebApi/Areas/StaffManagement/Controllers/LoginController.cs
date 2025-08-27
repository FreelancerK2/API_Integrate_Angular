using Microsoft.AspNetCore.Mvc;

namespace RtcWebApi.Areas.StaffManagement.Controllers
{
    /// <summary>
    /// Login page for academic staffs.
    /// 
    /// @Author: KRUY
    /// @date: 28/07/2025
    /// @update: 28/07/2025
    /// </summary>
    [ApiController]
    [Area("StaffManagement")]
    [Route("StaffManagement/[controller]")]
    public class LoginController : Controller
    {
        [HttpGet]
        public List<string> Index()
        {
            return ["Kruy","Vibol"];
        }
    }
}

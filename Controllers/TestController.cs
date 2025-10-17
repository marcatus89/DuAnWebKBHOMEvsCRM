using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnTotNghiep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() => Ok("✅ Đây là API công khai, ai cũng truy cập được.");

        [Authorize]
        [HttpGet("private")]
        public IActionResult Private()
        {
            var userName = User.Identity?.Name;
            return Ok($"🔒 Đây là API bảo vệ, bạn đang đăng nhập với tài khoản: {userName}");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult AdminOnly()
        {
            return Ok("👑 Đây là API chỉ dành cho Admin.");
        }

    }
}

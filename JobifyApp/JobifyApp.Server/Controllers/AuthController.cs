using Jobify.Application.Interfaces;
using Jobify.Application.Services;
using Jobify.Domain.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JobifyApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService , IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration; // مقداردهی

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // گرفتن خطاهای DataAnnotation با نام فیلد
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kv => kv.Key,
                        kv => kv.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    message = "اطلاعات وارد شده معتبر نیست",
                    errors
                });
            }

            var result = await _authService.RegisterAsync(model);

            return result switch
            {
                RegisterUserResult.Success => Created(string.Empty, new { message = "ثبت‌نام با موفقیت انجام شد" }),
                RegisterUserResult.EmailExists => Conflict(new { message = "ایمیل قبلاً ثبت شده است" }),
                RegisterUserResult.InvalidInput => BadRequest(new { message = "اطلاعات وارد شده ناقص است" }),
                _ => StatusCode(500, new { message = "خطایی در سرور رخ داده است" })
            };
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "ورودی نامعتبر است" });

            var result = await _authService.LoginAsync(model);

            if (!result.Success)
                return Unauthorized(new { message = result.Error });

            // ست کردن کوکی HttpOnly
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // فقط برای تست روی localhost، بعداً در Production true باشد
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            Response.Cookies.Append("token", result.Token, cookieOptions);

            // 🔹 بازگرداندن نقش کاربر به فرانت
            return Ok(new
            {
                message = "ورود با موفقیت انجام شد",
                role = result.UserRole   // ← اطمینان حاصل کن که LoginAsync نقش را هم برمی‌گرداند
            });
        }


        [HttpGet("checktoken")]
        public IActionResult CheckToken(string role = null)
        {
            var token = Request.Cookies["token"];
            if (string.IsNullOrEmpty(token))
                return Unauthorized();

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

                var principal = handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                // چک رول
                if (!string.IsNullOrEmpty(role))
                {
                    var userRole = principal.FindFirst(ClaimTypes.Role)?.Value;
                    if (userRole != role)
                        return Unauthorized();
                }

                return Ok(new { role = principal.FindFirst(ClaimTypes.Role)?.Value });
            }
            catch
            {
                return Unauthorized();
            }
        }


        [HttpPost("logout")]
        public IActionResult Logout()
        {
            if (Request.Cookies["token"] != null)
            {
                Response.Cookies.Delete("token");
            }
            return Ok(new { message = "خروج انجام شد" });
        }



      



    }
}


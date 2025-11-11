using Jobify.Application.Interfaces;
using Jobify.Domain.ViewModels.User;
using Microsoft.AspNetCore.Mvc;

namespace JobifyApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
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

            return Ok(new { token = result.Token, message = "ورود با موفقیت انجام شد" });
        }
    }
}


using Jobify.Application.Interfaces;
using Jobify.Domain.ViewModels.Company;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobifyApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;

        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized(new { message = "شناسه کاربر یافت نشد" });

            int userId = int.Parse(userIdClaim.Value);
            var profile = await _companyService.GetProfileByUserIdAsync(userId);

            if (profile == null)
                return NotFound(new { message = "پروفایل یافت نشد" });

            return Ok(profile);
        }


        [HttpPut("edit")]
        public async Task<IActionResult> EditProfile([FromForm] CompanyProfileEditViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized(new { message = "شناسه کاربر یافت نشد" });

            int userId = int.Parse(userIdClaim.Value);

            var success = await _companyService.UpdateProfileAsync(userId, model);
            if (!success)
                return NotFound(new { message = "ویرایش انجام نشد، اطلاعات یافت نشد" });

            return Ok(new { message = "پروفایل با موفقیت ویرایش شد ✅" });
        }

    }
}

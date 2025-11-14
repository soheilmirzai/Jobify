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
    [Authorize(Roles = "CompanyUser")]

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

        [HttpGet("job-categories")]
        public async Task<IActionResult> GetJobCategories()
        {
            var categories = await _companyService.GetAllJobCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("cities")]
        public async Task<IActionResult> GetCities()
        {
            var cities = await _companyService.GetAllCitiesAsync();
            return Ok(cities);
        }

        [HttpPost("create-jobpost")]
        public async Task<IActionResult> CreateJobPost([FromBody] CreateJobPostViewModel model)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                    return Unauthorized(new { message = "شناسه کاربر یافت نشد" });

                int userId = int.Parse(userIdClaim.Value);
                model.UserId = userId;

                // اعتبارسنجی فیلدهای اجباری
                if (string.IsNullOrWhiteSpace(model.Title))
                    return BadRequest(new { message = "عنوان آگهی نمی‌تواند خالی باشد" });

                if (string.IsNullOrWhiteSpace(model.JobDescription))
                    return BadRequest(new { message = "شرح شغلی نمی‌تواند خالی باشد" });

                if (model.CategoryId <= 0)
                    return BadRequest(new { message = "دسته‌بندی شغلی معتبر انتخاب نشده است" });

                if (model.CityId <= 0)
                    return BadRequest(new { message = "شهر یا محل استخدام معتبر انتخاب نشده است" });

                var jobPost = await _companyService.CreateJobPostAsync(model);
                if (jobPost == null)
                    return StatusCode(500, new { message = "خطای داخلی سرور هنگام ایجاد آگهی" });

                return Ok(new { message = "آگهی با موفقیت ثبت شد ✅", jobPostId = jobPost.Id });
            }
            catch (Exception ex)
            {
                // در حالت توسعه می‌توانید StackTrace هم اضافه کنید
                return StatusCode(500, new { message = "خطای داخلی سرور: " + ex.Message });
            }
        }

       
        [HttpGet("jobposts")]
        public async Task<IActionResult> GetCompanyJobPosts()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized(new { message = "شناسه کاربر یافت نشد" });

            int userId = int.Parse(userIdClaim.Value);

            var jobPosts = await _companyService.GetCompanyJobPostsAsync(userId);

            return Ok(jobPosts);
        }

        [HttpGet("jobpost/{id}")]
        public async Task<IActionResult> GetJobPost(int id)
        {
            try
            {
                var jobPost = await _companyService.GetJobPostByIdAsync(id);
                if (jobPost == null)
                    return NotFound(new { message = "آگهی یافت نشد" });

                // تبدیل به DTO ساده برای کلاینت
                var result = new
                {
                    jobPost.Id,
                    jobPost.Title,
                    jobPost.JobDescription,
                    jobPost.CategoryId,
                    jobPost.CityId,
                    jobPost.SalaryRange,
                    EmploymentType = (int)jobPost.EmploymentType,
                    GenderRequirement = (int)jobPost.GenderRequirement,
                    MilitaryStatus = (int)jobPost.MilitaryStatus,
                    jobPost.MinExperience,
                    jobPost.MinEducation,
                    JobPostSkills = jobPost.JobPostSkills.Select(s => new { s.SkillName }).ToList()
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "خطای داخلی سرور: " + ex.Message });
            }
        }

        [HttpPut("edit-jobpost")]
        public async Task<IActionResult> EditJobPost([FromBody] EditJobPostViewModel model)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                    return Unauthorized(new { message = "شناسه کاربر یافت نشد" });

                int userId = int.Parse(userIdClaim.Value);
                model.UserId = userId;

                // اعتبارسنجی فیلدهای اجباری
                if (string.IsNullOrWhiteSpace(model.Title))
                    return BadRequest(new { message = "عنوان آگهی نمی‌تواند خالی باشد" });

                if (string.IsNullOrWhiteSpace(model.JobDescription))
                    return BadRequest(new { message = "شرح شغلی نمی‌تواند خالی باشد" });

                if (model.CategoryId <= 0)
                    return BadRequest(new { message = "دسته‌بندی شغلی معتبر انتخاب نشده است" });

                if (model.CityId <= 0)
                    return BadRequest(new { message = "شهر یا محل استخدام معتبر انتخاب نشده است" });

                // بررسی مالکیت آگهی
                if (!await _companyService.IsJobPostOwnerAsync(model.Id, userId))
                    return StatusCode(403, new { message = "شما مجوز ویرایش این آگهی را ندارید" }); // تغییر این خط

                var jobPost = await _companyService.UpdateJobPostAsync(model);
                if (jobPost == null)
                    return StatusCode(500, new { message = "خطای داخلی سرور هنگام ویرایش آگهی" });

                return Ok(new { message = "آگهی با موفقیت ویرایش شد ✅", jobPostId = jobPost.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "خطای داخلی سرور: " + ex.Message });
            }
        }


        [HttpDelete("delete-jobpost/{id}")]
        public async Task<IActionResult> DeleteJobPost(int id)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                    return Unauthorized(new { message = "شناسه کاربر یافت نشد" });

                int userId = int.Parse(userIdClaim.Value);

                // بررسی مالکیت
                if (!await _companyService.IsJobPostOwnerAsync(id, userId))
                    return StatusCode(403, new { message = "شما مجوز حذف این آگهی را ندارید" });

                bool deleted = await _companyService.DeleteJobPostAsync(id);
                if (!deleted)
                    return StatusCode(500, new { message = "خطا در حذف آگهی" });

                return Ok(new { message = "آگهی با موفقیت حذف شد ✅" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "خطای داخلی سرور: " + ex.Message });
            }
        }


    }
}

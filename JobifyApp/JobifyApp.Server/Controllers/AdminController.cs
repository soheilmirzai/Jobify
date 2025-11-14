using Jobify.Application.Interfaces;
using Jobify.Domain.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobifyApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;
        private readonly ICompanyService _companyService;

        public AdminController(IAdminService service, ICompanyService companyService)
        {
            _service = service;
            _companyService = companyService;
        }

        [HttpGet("get-jobposts")]
        public async Task<IActionResult> GetJobPosts([FromQuery] JobPostFilterViewModel filter)
        {
            var result = await _service.GetFilteredJobPostsAsync(filter);
            return Ok(result);
        }

        [HttpGet("job-categories")]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _companyService.GetAllJobCategoriesAsync();
            return Ok(result);
        }
    }
}

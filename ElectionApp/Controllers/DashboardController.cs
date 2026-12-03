using ElectionApp.Helpers;
using ElectionApp.Models;
using ElectionApp.ViewModels;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectionApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDashboardService _dashboardService;
        private readonly string title = "Dashboard";
        public DashboardController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor, IDashboardService dashboardService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _dashboardService = dashboardService;
        }
        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [Authorize]
        public async Task<IActionResult> GetDashbaordData()
        {
            try
            {
                var dashboardVM = await _dashboardService.GetSummaryAsync();
                return Ok(new ResponseBaseModel<DashboardVMRsp>
                {
                    Message = "Dashboard Data Found",
                    StatusCode = System.Net.HttpStatusCode.OK,
                    ResponseObject = new DashboardVMRsp { VMResponse = dashboardVM }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<DashboardVMRsp>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetDashbaordData in DashboardController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpGet("ConstituenciesData")]
        public async Task<IActionResult> GetConstituenciesData([FromQuery] DashboardFilterRequest? filter)
        {
            try
            {
                var mappedVM = await _dashboardService.GetConstituenciesDataAsync(filter);
                if (mappedVM.Count > 0)
                {
                    return Ok(new ResponseBaseModel<DashboardConstituencyVMListRsp>
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Mappings Found",
                        ResponseObject = new DashboardConstituencyVMListRsp { VMResponse = mappedVM }
                    });
                }

                return NotFound(new ResponseBaseModel<DashboardConstituencyVMListRsp>
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new DashboardConstituencyVMListRsp { VMResponse = new List<DashboardConstituencyVM>() }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<DashboardConstituencyVMListRsp>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetConstituenciesData in DashboardController due to {ex}",
                    ResponseObject = null
                });
            }
        }
    }
}

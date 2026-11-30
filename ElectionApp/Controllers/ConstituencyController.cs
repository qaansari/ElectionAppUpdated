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
    [Authorize]
    public class ConstituencyController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int UserID;
        private readonly string title = "Constituency";
        public ConstituencyController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            UserID = Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Get All Constituencies
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var constituencies = _dbContext.Constituencies.Where(x => x.IsDeleted == false).AsNoTracking().ToList();
                var mappedVM = _mapper.Map<List<Constituency>, List<ConstituencyVM>>(constituencies);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<ConstituencyVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Constituencies Found",
                        ResponseObject = new ConstituencyVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<ConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new ConstituencyVMListRsp()
                    {
                        VMResponse = new List<ConstituencyVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<PartyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in ConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add Constituency
        [HttpPost]
        public async Task<IActionResult> Add(ConstituencyVM Model)
        {
            try
            {
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                var existingConstituency = _dbContext.Constituencies.FirstOrDefault(x => x.IsDeleted == false && x.Title == Model.Title && x.ConstituencyNo == Model.ConstituencyNo);
                if (existingConstituency == null)
                {
                    var constituency = _mapper.Map<Constituency>(Model);
                    _dbContext.Constituencies.Add(constituency);
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<ConstituencyVM>(constituency);
                    var SRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Added",
                        ResponseObject = new ConstituencyVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new ConstituencyVMRsp()
                        {
                            VMResponse = new ConstituencyVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in ConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Constituency
        [HttpPut]
        public async Task<IActionResult> Update(ConstituencyVM Model)
        {
            try
            {
                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                var existingConstituency = _dbContext.Constituencies.FirstOrDefault(x => x.IsDeleted == false && x.ConstituencyID != Model.ConstituencyID && x.Title == Model.Title);
                if (existingConstituency == null)
                {
                    var constituency = _mapper.Map<Constituency>(Model);
                    _dbContext.Entry(constituency).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<ConstituencyVM>(constituency);
                    var SRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Updated",
                        ResponseObject = new ConstituencyVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    existingConstituency.Title = Model.Title.Trim();
                    existingConstituency.UrduTitle = Model.UrduTitle.Trim();
                    existingConstituency.ConstituencyNo = Model.ConstituencyNo;
                    var mappedVM = _mapper.Map<ConstituencyVM>(existingConstituency);
                    var SRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Updated",
                        ResponseObject = new ConstituencyVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in ConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Delete Party
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var constituency = _dbContext.Constituencies.FirstOrDefault(x => x.ConstituencyID == id && x.IsDeleted == false);
                if (constituency == null)
                {
                    var NFRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                constituency.DeletedByUserID = UserID;
                constituency.DeletedDateTime = DateTime.UtcNow;
                constituency.IsDeleted = true;
                _dbContext.Entry(constituency).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Deleted",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in ConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Party By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            try
            {
                var constituency = _dbContext.Constituencies.AsNoTracking().FirstOrDefault(x => x.ConstituencyID == id && x.IsDeleted == false);
                if (constituency == null)
                {
                    var NFRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<ConstituencyVM>(constituency);
                var SRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new ConstituencyVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in ConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

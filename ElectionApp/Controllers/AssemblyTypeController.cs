using ElectionApp.Helpers;
using ElectionApp.Models;
using ElectionApp.ViewModels;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ElectionApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssemblyTypeController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int UserID;
        private readonly string title = "Assembly Type";
        private readonly string _CacheKey = "dash:assemblytypes";
        private readonly IMemoryCache _cache;
        public AssemblyTypeController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor, IMemoryCache cache)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _cache = cache;
            UserID = Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Get All Assembly Types
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var assemblyTypes = _dbContext.AssemblyTypes.Where(x => x.IsDeleted == false).AsNoTracking().ToList();
                var mappedVM = _mapper.Map<List<AssemblyType>, List<AssemblyTypeVM>>(assemblyTypes);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<AssemblyTypeVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Assembly Types Found",
                        ResponseObject = new AssemblyTypeVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<AssemblyTypeVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new AssemblyTypeVMListRsp()
                    {
                        VMResponse = new List<AssemblyTypeVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<AssemblyTypeVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in AssemblyTypeController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add Assembly Type
        [HttpPost]
        public async Task<IActionResult> Add(AssemblyTypeVM Model)
        {
            try
            {
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                var existingAssemblyType = _dbContext.AssemblyTypes.FirstOrDefault(x => x.IsDeleted == false && (x.Title == Model.Title || x.UrduTitle == Model.UrduTitle));
                if (existingAssemblyType == null)
                {
                    var AssemblyType = _mapper.Map<AssemblyType>(Model);
                    _dbContext.AssemblyTypes.Add(AssemblyType);
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<AssemblyTypeVM>(AssemblyType);
                    var SRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Added",
                        ResponseObject = new AssemblyTypeVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    _cache.Remove(_CacheKey);
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new AssemblyTypeVMRsp()
                        {
                            VMResponse = new AssemblyTypeVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in AssemblyTypeController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Assembly Type
        [HttpPut]
        public async Task<IActionResult> Update(AssemblyTypeVM Model)
        {
            try
            {
                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                var existingAssemblyType = _dbContext.AssemblyTypes.FirstOrDefault(x => x.IsDeleted == false && x.AssemblyTypeID != Model.AssemblyTypeID && (x.Title == Model.Title || x.UrduTitle == Model.UrduTitle));
                if (existingAssemblyType == null)
                {
                    var AssemblyType = _mapper.Map<AssemblyType>(Model);
                    _dbContext.Entry(AssemblyType).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<AssemblyTypeVM>(AssemblyType);
                    var SRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Updated",
                        ResponseObject = new AssemblyTypeVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    _cache.Remove(_CacheKey);
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new AssemblyTypeVMRsp()
                        {
                            VMResponse = new AssemblyTypeVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in AssemblyTypeController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Delete Assembly Type
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var AssemblyType = _dbContext.AssemblyTypes.FirstOrDefault(x => x.AssemblyTypeID == id && x.IsDeleted == false);
                if (AssemblyType == null)
                {
                    var NFRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                AssemblyType.DeletedByUserID = UserID;
                AssemblyType.DeletedDateTime = DateTime.UtcNow;
                AssemblyType.IsDeleted = true;
                _dbContext.Entry(AssemblyType).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Deleted",
                    ResponseObject = null
                };
                _cache.Remove(_CacheKey);
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in AssemblyTypeController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Assembly Type By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            try
            {
                var AssemblyType = _dbContext.AssemblyTypes.AsNoTracking().FirstOrDefault(x => x.AssemblyTypeID == id && x.IsDeleted == false);
                if (AssemblyType == null)
                {
                    var NFRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<AssemblyTypeVM>(AssemblyType);
                var SRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new AssemblyTypeVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<AssemblyTypeVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in AssemblyTypeController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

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
    public class PartyController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly int UserID;
        private readonly string title = "Party";
        private readonly IMemoryCache _cache;
        private readonly string _CacheKey = "dash:parties";
        public PartyController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment,IMemoryCache cache)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            _cache = cache;
            UserID = Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Get All Parties
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var parties = _dbContext.Parties.Where(x => x.IsDeleted == false).AsNoTracking().ToList();
                var mappedVM = _mapper.Map<List<Party>, List<PartyVM>>(parties);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<PartyVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Parties Found",
                        ResponseObject = new PartyVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<PartyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new PartyVMListRsp()
                    {
                        VMResponse = new List<PartyVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<PartyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in PartyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add Party
        [HttpPost]
        public async Task<IActionResult> Add(PartyVM Model)
        {
            try
            {
                if (!string.IsNullOrEmpty(Model.ImageBase64String))
                {
                    var rootPath = _webHostEnvironment.WebRootPath;
                    var folderPath = Path.Combine(rootPath, "PartySymbols");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var file = Model.ImageBase64String.Split("~");
                    var filename = Guid.NewGuid().ToString() + Path.GetExtension(file[0]);
                    Model.ImageURL = filename;
                    var filePath = Path.Combine(folderPath, filename);
                    await AppHelper.CreateImage(Model.ImageBase64String, filePath);
                }
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                var existingParty = _dbContext.Parties.FirstOrDefault(x => x.IsDeleted == false && (x.Title == Model.Title || x.UrduTitle == Model.UrduTitle));
                if (existingParty == null)
                {
                    var party = _mapper.Map<Party>(Model);
                    _dbContext.Parties.Add(party);
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<PartyVM>(party);
                    var SRsp = new ResponseBaseModel<PartyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Added",
                        ResponseObject = new PartyVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    _cache.Remove(_CacheKey);
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<PartyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new PartyVMRsp()
                        {
                            VMResponse = new PartyVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<PartyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in PartyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Party
        [HttpPut]
        public async Task<IActionResult> Update(PartyVM Model)
        {
            try
            {
                if (!string.IsNullOrEmpty(Model.ImageBase64String))
                {
                    var rootPath = _webHostEnvironment.WebRootPath;
                    var folderPath = Path.Combine(rootPath, "PartySymbols");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var file = Model.ImageBase64String.Split("~");
                    var filename = Guid.NewGuid().ToString() + Path.GetExtension(file[0]);
                    Model.ImageURL = filename;
                    var filePath = Path.Combine(folderPath, filename);
                    await AppHelper.CreateImage(Model.ImageBase64String, filePath);
                }
                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                var existingParty = _dbContext.Parties.FirstOrDefault(x => x.IsDeleted == false && x.PartyID != Model.PartyID && (x.Title == Model.Title || x.UrduTitle == Model.UrduTitle));
                if (existingParty == null)
                {
                    var party = _mapper.Map<Party>(Model);
                    _dbContext.Entry(party).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<PartyVM>(party);
                    var SRsp = new ResponseBaseModel<PartyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Updated",
                        ResponseObject = new PartyVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    _cache.Remove(_CacheKey);
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<PartyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new PartyVMRsp()
                        {
                            VMResponse = new PartyVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<PartyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in PartyController due to {ex}",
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
                var party = _dbContext.Parties.FirstOrDefault(x => x.PartyID == id && x.IsDeleted == false);
                if (party == null)
                {
                    var NFRsp = new ResponseBaseModel<PartyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                party.DeletedByUserID = UserID;
                party.DeletedDateTime = DateTime.UtcNow;
                party.IsDeleted = true;
                _dbContext.Entry(party).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<PartyVMRsp>()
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

                var TRsp = new ResponseBaseModel<PartyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in PartyController due to {ex}",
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
                var party = _dbContext.Parties.AsNoTracking().FirstOrDefault(x => x.PartyID == id && x.IsDeleted == false);
                if (party == null)
                {
                    var NFRsp = new ResponseBaseModel<PartyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<PartyVM>(party);
                var SRsp = new ResponseBaseModel<PartyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new PartyVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<PartyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in PartyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

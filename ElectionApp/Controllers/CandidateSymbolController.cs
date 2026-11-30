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
    public class CandidateSymbolController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly int UserID;
        private readonly string title = "Candidate Symbol";
        public CandidateSymbolController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            UserID = Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Get All Candidate Symbols
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var candidateSymbols = _dbContext.CandidateSymbols.Where(x => x.IsDeleted == false).AsNoTracking().ToList();
                var mappedVM = _mapper.Map<List<CandidateSymbol>, List<CandidateSymbolVM>>(candidateSymbols);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<CandidateSymbolVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Candidate Symbols Found",
                        ResponseObject = new CandidateSymbolVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<CandidateSymbolVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new CandidateSymbolVMListRsp()
                    {
                        VMResponse = new List<CandidateSymbolVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateSymbolVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in CandidateSymbolController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add Candidate Symbol
        [HttpPost]
        public async Task<IActionResult> Add(CandidateSymbolVM Model)
        {
            try
            {
                string FormattedFileName = "";
                string extension = "";
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                var ExistingCandidateSymbol = _dbContext.CandidateSymbols.FirstOrDefault(x => x.IsDeleted == false && x.EnglishName == Model.EnglishName);
                if (ExistingCandidateSymbol == null)
                {
                    var CandidateSymbol = _mapper.Map<CandidateSymbol>(Model);

                    _dbContext.CandidateSymbols.Add(CandidateSymbol);
                    await _dbContext.SaveChangesAsync();
                    if (!string.IsNullOrEmpty(Model.ImageBase64String))
                    {
                        var rootPath = _webHostEnvironment.WebRootPath;
                        var folderPath = Path.Combine(rootPath, "CandidateSymbols");
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        var file = Model.ImageBase64String.Split("~");
                        if (Model.EnglishName.Contains(" "))
                        {
                            FormattedFileName = Model.EnglishName.Replace(" ", "").Trim();
                        }
                        else
                        {
                            FormattedFileName = Model.EnglishName.Trim();
                        }
                        extension = Path.GetExtension(file[0]);
                        var filename = FormattedFileName + "____" + CandidateSymbol.CandidateSymbolID + extension;
                        CandidateSymbol.URL = filename;
                        var filePath = Path.Combine(folderPath, filename);
                        await AppHelper.CreateImage(Model.ImageBase64String, filePath);
                        _dbContext.ChangeTracker.Clear();
                        _dbContext.Entry(CandidateSymbol).State = EntityState.Modified;
                        await _dbContext.SaveChangesAsync();
                    }
                    var mappedVM = _mapper.Map<CandidateSymbolVM>(CandidateSymbol);
                    var SRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Added",
                        ResponseObject = new CandidateSymbolVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new CandidateSymbolVMRsp()
                        {
                            VMResponse = new CandidateSymbolVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in CandidateSymbolController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Candidate Symbol
        [HttpPut]
        public async Task<IActionResult> Update(CandidateSymbolVM Model)
        {
            try
            {
                string FormattedFileName = "";
                string extension = "";

                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                var existingCandidateSymbol = _dbContext.CandidateSymbols.FirstOrDefault(x => x.IsDeleted == false && x.CandidateSymbolID != Model.CandidateSymbolID && x.EnglishName == Model.EnglishName);
                if (existingCandidateSymbol == null)
                {
                    var CandidateSymbol = _mapper.Map<CandidateSymbol>(Model);
                    if (!string.IsNullOrEmpty(Model.ImageBase64String))
                    {
                        var rootPath = _webHostEnvironment.WebRootPath;
                        var folderPath = Path.Combine(rootPath, "CandidateSymbols");
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        var file = Model.ImageBase64String.Split("~");
                        if (Model.EnglishName.Contains(" "))
                        {
                            FormattedFileName = Model.EnglishName.Replace(" ", "").Trim();
                        }
                        else
                        {
                            FormattedFileName = Model.EnglishName.Trim();
                        }
                        extension = Path.GetExtension(file[0]);
                        var filename = FormattedFileName + "____" + CandidateSymbol.CandidateSymbolID + extension;
                        CandidateSymbol.URL = filename;
                        var filePath = Path.Combine(folderPath, filename);
                        await AppHelper.CreateImage(Model.ImageBase64String, filePath);
                    }
                    _dbContext.ChangeTracker.Clear();
                    _dbContext.Entry(CandidateSymbol).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<CandidateSymbolVM>(CandidateSymbol);
                    var SRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Updated",
                        ResponseObject = new CandidateSymbolVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new CandidateSymbolVMRsp()
                        {
                            VMResponse = new CandidateSymbolVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in CandidateSymbolController due to {ex}",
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
                var CandidateSymbol = _dbContext.CandidateSymbols.FirstOrDefault(x => x.CandidateSymbolID == id && x.IsDeleted == false);
                if (CandidateSymbol == null)
                {
                    var NFRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                CandidateSymbol.DeletedByUserID = UserID;
                CandidateSymbol.DeletedDateTime = DateTime.UtcNow;
                CandidateSymbol.IsDeleted = true;
                _dbContext.ChangeTracker.Clear();
                _dbContext.Entry(CandidateSymbol).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Deleted",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in CandidateSymbolController due to {ex}",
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
                var CandidateSymbol = _dbContext.CandidateSymbols.AsNoTracking().FirstOrDefault(x => x.CandidateSymbolID == id && x.IsDeleted == false);
                if (CandidateSymbol == null)
                {
                    var NFRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<CandidateSymbolVM>(CandidateSymbol);
                var SRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new CandidateSymbolVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateSymbolVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in CandidateSymbolController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

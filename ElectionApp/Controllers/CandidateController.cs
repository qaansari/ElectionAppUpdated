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
    public class CandidateController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int UserID;
        private readonly string title = "Candidate";
        public CandidateController(AppDbContext dbContext, IMapper mapper, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            UserID = Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Get All Candidates
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var candidates = _dbContext.Candidates.Include(x => x.Party).Where(x => x.IsDeleted == false)
                    .AsNoTracking()
                    .ToList();
                var mappedVM = _mapper.Map<List<Candidate>, List<CandidateVM>>(candidates);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<CandidateVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{candidates.Count} Candidates Found",
                        ResponseObject = new CandidateVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<CandidateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new CandidateVMListRsp()
                    {
                        VMResponse = new List<CandidateVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in CandidateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add Candidate
        [HttpPost]
        public async Task<IActionResult> Add(CandidateVM Model)
        {
            try
            {
                string FormattedFileName = "";
                string extension = "";
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                var candidate = _mapper.Map<Candidate>(Model);
                _dbContext.Candidates.Add(candidate);
                await _dbContext.SaveChangesAsync();
                if (!string.IsNullOrEmpty(Model.ImageBase64String))
                {
                    var rootPath = _webHostEnvironment.WebRootPath;
                    var folderPath = Path.Combine(rootPath, "CandidateImages");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var file = Model.ImageBase64String.Split("~");
                    if (candidate.Name.Contains(" "))
                    {
                        FormattedFileName = candidate.Name.Replace(" ", "").Trim();
                    }
                    else
                    {
                        FormattedFileName = candidate.Name.Trim();
                    }
                    extension = Path.GetExtension(file[0]);
                    var filename = FormattedFileName + "____" + candidate.CandidateID + extension;
                    candidate.ImageURL = filename;
                    var filePath = Path.Combine(folderPath, filename);
                    await AppHelper.CreateImage(Model.ImageBase64String, filePath);
                    _dbContext.ChangeTracker.Clear();
                    _dbContext.Entry(candidate).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                }
                else
                {
                    candidate.ImageURL = "default-user.png";
                    _dbContext.ChangeTracker.Clear();
                    _dbContext.Entry(candidate).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                }

                var mappedVM = _mapper.Map<CandidateVM>(candidate);
                var SRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Added",
                    ResponseObject = new CandidateVMRsp()
                    {
                        VMResponse = mappedVM
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in CandidateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Candidate
        [HttpPut]
        public async Task<IActionResult> Update(CandidateVM Model)
        {
            try
            {
                string FormattedFileName = "";
                string extension = "";

                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                var candidate = _mapper.Map<Candidate>(Model);
                if (!string.IsNullOrEmpty(Model.ImageBase64String))
                {
                    var rootPath = _webHostEnvironment.WebRootPath;
                    var folderPath = Path.Combine(rootPath, "CandidateImages");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var file = Model.ImageBase64String.Split("~");
                    if (candidate.Name.Contains(" "))
                    {
                        FormattedFileName = candidate.Name.Replace(" ", "").Trim();
                    }
                    else
                    {
                        FormattedFileName = candidate.Name.Trim();
                    }
                    extension = Path.GetExtension(file[0]);
                    var filename = FormattedFileName + "____" + candidate.CandidateID + extension;
                    candidate.ImageURL = filename;
                    var filePath = Path.Combine(folderPath, filename);
                    await AppHelper.CreateImage(Model.ImageBase64String, filePath);
                }
                _dbContext.ChangeTracker.Clear();
                _dbContext.Entry(candidate).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var mappedVM = _mapper.Map<CandidateVM>(candidate);
                var SRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Updated",
                    ResponseObject = new CandidateVMRsp()
                    {
                        VMResponse = mappedVM
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in CandidateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Delete Candidate
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var candidate = _dbContext.Candidates.FirstOrDefault(x => x.CandidateID == id && x.IsDeleted == false);
                if (candidate == null)
                {
                    var NFRsp = new ResponseBaseModel<CandidateVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                candidate.DeletedByUserID = UserID;
                candidate.DeletedDateTime = DateTime.UtcNow;
                candidate.IsDeleted = true;
                _dbContext.Entry(candidate).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Deleted",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in CandidateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Candidate By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            try
            {
                var candidate = _dbContext.Candidates.AsNoTracking().FirstOrDefault(x => x.CandidateID == id && x.IsDeleted == false);
                if (candidate == null)
                {
                    var NFRsp = new ResponseBaseModel<CandidateVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<CandidateVM>(candidate);
                var SRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new CandidateVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in CandidateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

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
        private readonly string title = "Dashboard";
        public DashboardController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        [Authorize]
        public async Task<IActionResult> GetDashbaordData()
        {
            try
            {
                var dashboardVM = new DashbaordVM();
                dashboardVM.TotalCandidates = _dbContext.Candidates.Where(x => x.IsDeleted == false).Count();
                dashboardVM.TotalConstituencies = _dbContext.Constituencies.Where(x => x.IsDeleted == false).Count();
                var SucessRsp = new ResponseBaseModel<DashboardVMRsp>()
                {
                    Message = "Dashboard Data Found",
                    StatusCode = System.Net.HttpStatusCode.OK,
                    ResponseObject = new DashboardVMRsp()
                    {
                        VMResponse = dashboardVM
                    }
                };
                return Ok(SucessRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<AssemblyTypeVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetDashbaordData in DashboardController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        [HttpGet("ConstituenciesData")]
        public async Task<IActionResult> GetConstituenciesData()
        {
            try
            {
                var candidateConstituencies = _dbContext.CandidateConstituenciesMappings
                    .Include(X => X.Constituency)
                    .Include(x => x.AssemblyType)
                    .OrderBy(x => x.ConstituencyID)
                    .Where(x => x.IsDeleted == false)
                    .AsNoTracking()
                    .ToList();
                foreach (var _candidateConstituency in candidateConstituencies)
                {
                    var electionTemlate = _dbContext.ElectionTemplates.AsNoTracking().Where(x => x.ConstituencyID == _candidateConstituency.ConstituencyID
                    && x.AssemblyTypeID == _candidateConstituency.AssemblyTypeID
                    && x.IsDeleted == false).FirstOrDefault();

                    if (electionTemlate != null)
                    {
                        _candidateConstituency.ElectionTemplateID = electionTemlate.ElectionTemplateID;
                    }
                    if (_candidateConstituency.CandidatesIDs.Contains(","))
                    {
                        var MultipleCandidateIDs = _candidateConstituency.CandidatesIDs.Split(",");
                        if (_candidateConstituency.Candidates.Count == 0)
                        {
                            var currentResultTemplatesForElectionTemplate = _dbContext.ResultTemplates
                                                                            .Include(x => x.Candidate)
                                                                            .ThenInclude(x => x.Party)
                                                                            .Where(x => x.IsDeleted == false
                                                                            && x.ElectionTemplateID == _candidateConstituency.ElectionTemplateID
                                                                            && MultipleCandidateIDs.Contains(x.CandidateID.ToString()))
                                                                               .Select(x => new CandidateVM()
                                                                               {
                                                                                   CandidateID = x.CandidateID,
                                                                                   Name = x.Candidate.Name,
                                                                                   UrduName = x.Candidate.UrduName,
                                                                                   Gender = x.Candidate.Gender,
                                                                                   NoOfVotes = x.NoOfVotes,
                                                                                   IsLeading = x.IsLeading,
                                                                                   IsRunnerUp = x.IsRunnerUp,
                                                                                   IsWinner = x.IsWinner,
                                                                                   ImageURL = x.Candidate.ImageURL,
                                                                                   PartyEnglishName = x.Candidate.Party.Title,
                                                                                   UpdatedDateTime = x.UpdatedDateTime
                                                                               })
                                                                              .AsNoTracking()
                                                                              .ToList();
                            _candidateConstituency.Candidates = currentResultTemplatesForElectionTemplate;
                        }
                        var CandidateNames = _dbContext.Candidates
                            .Include(x => x.Party)
                            .Where(x => MultipleCandidateIDs.Contains(x.CandidateID.ToString()) && x.IsDeleted == false)
                            .Select(x => new
                            {
                                EnglishNames = x.Name,
                                UrduNames = x.UrduName,
                                PartyEnglishName = x.Party.Title,
                                PartyUrduName = x.Party.UrduTitle
                            }).ToList();
                        if (CandidateNames != null && CandidateNames.Count > 1)
                        {
                            _candidateConstituency.CandidateEnglishNames = String.Join(",", CandidateNames.Select(x => x.EnglishNames));
                            _candidateConstituency.CandidateUrduNames = String.Join(",", CandidateNames.Select(x => x.UrduNames));
                            _candidateConstituency.CandidatePartyEnglishName = String.Join(",", CandidateNames.Select(x => x.PartyEnglishName));
                            _candidateConstituency.CandidatePartyUrduName = String.Join(",", CandidateNames.Select(x => x.PartyUrduName));
                        }
                    }
                    else
                    {
                        var CandidateID = Convert.ToInt32(_candidateConstituency.CandidatesIDs);
                        var currentResultTemplatesForElectionTemplate = _dbContext.ResultTemplates
                                                                            .Include(x => x.Candidate)
                                                                            .ThenInclude(x => x.Party)
                                                                            .Where(x => x.IsDeleted == false &&
                                                                              x.CandidateID == CandidateID)
                                                                               .Select(x => new CandidateVM()
                                                                               {
                                                                                   CandidateID = x.CandidateID,
                                                                                   Name = x.Candidate.Name,
                                                                                   UrduName = x.Candidate.UrduName,
                                                                                   Gender = x.Candidate.Gender,
                                                                                   NoOfVotes = x.NoOfVotes,
                                                                                   IsLeading = x.IsLeading,
                                                                                   IsRunnerUp = x.IsRunnerUp,
                                                                                   IsWinner = x.IsWinner,
                                                                                   ImageURL = x.Candidate.ImageURL,
                                                                                   PartyEnglishName = x.Candidate.Party.Title,
                                                                                   UpdatedDateTime = x.UpdatedDateTime
                                                                               })
                                                                              .AsNoTracking()

                                                                              .ToList();
                        _candidateConstituency.Candidates = currentResultTemplatesForElectionTemplate;
                        var _candidate = _dbContext.Candidates.Where(x => x.IsDeleted == false && x.CandidateID == CandidateID).Select(x => new
                        {
                            EnglishNames = x.Name,
                            UrduNames = x.UrduName,
                            PartyEnglishName = x.Party.Title,
                            PartyUrduName = x.Party.UrduTitle
                        })
                            .FirstOrDefault();
                        if (_candidate != null)
                        {
                            _candidateConstituency.CandidateEnglishNames = _candidate.EnglishNames;
                            _candidateConstituency.CandidateUrduNames = _candidate.UrduNames;
                            _candidateConstituency.CandidatePartyEnglishName = _candidate.PartyEnglishName;
                            _candidateConstituency.CandidatePartyUrduName = _candidate.PartyUrduName;
                        }
                    }
                }
                var mappedVM = _mapper.Map<List<CandidateConstituency>, List<DashboardConstituencyVM>>(candidateConstituencies);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<DashboardConstituencyVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Mappings Found",
                        ResponseObject = new DashboardConstituencyVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<DashboardConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No Constituencies Found",
                    ResponseObject = new DashboardConstituencyVMListRsp()
                    {
                        VMResponse = new List<DashboardConstituencyVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<DashboardConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetConstituenciesData in DashboardController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

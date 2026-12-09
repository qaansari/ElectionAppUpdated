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
    public class ElectionTemplateController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int UserID;
        private readonly string title = "Election Template";
        public ElectionTemplateController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            UserID = _httpContextAccessor.HttpContext.User.FindFirst("UserID") == null ? 0 : Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Get All Election Templates
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var CandidatesList = new List<CandidateVM>();
                var electionTemplates = _dbContext.ElectionTemplates
                    .Include(x => x.AssemblyType)
                    .Include(x => x.Constituency)
                    .Include(x => x.ResultTemplates)
                    .Where(x => x.IsDeleted == false).AsNoTracking().ToList();
                foreach (var _et in electionTemplates)
                {
                    if (_et.CandidatesIDs.Contains(","))
                    {
                        var MultipleCandidateIDs = _et.CandidatesIDs.Split(",");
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
                            _et.CandidateEnglishNames = String.Join(",", CandidateNames.Select(x => x.EnglishNames));
                            _et.CandidateUrduNames = String.Join(",", CandidateNames.Select(x => x.UrduNames));
                            _et.CandidatePartyEnglishName = String.Join(",", CandidateNames.Select(x => x.PartyEnglishName));
                            _et.CandidatePartyUrduName = String.Join(",", CandidateNames.Select(x => x.PartyUrduName));
                        }
                        CandidatesList = _dbContext.Candidates
                           .Include(x => x.Party)
                           .Where(x => MultipleCandidateIDs.Contains(x.CandidateID.ToString()) && x.IsDeleted == false)
                           .Select(x => new CandidateVM()
                           {
                               CandidateID = x.CandidateID,
                               Name = x.Name,
                               Gender = x.Gender,
                               PartyID = x.PartyID,
                               PartyEnglishName = x.Party.Title,
                               PartyUrduName = x.Party.UrduTitle,
                               ImageURL = x.ImageURL
                           }).ToList();
                        if (CandidatesList != null && CandidatesList.Count > 0)
                        {
                            _et.Candidates = CandidatesList;
                        }
                    }
                    else
                    {
                        var CandidateID = Convert.ToInt32(_et.CandidatesIDs);
                        CandidatesList = _dbContext.Candidates
                           .Include(x => x.Party)
                           .Where(x => x.CandidateID == CandidateID
                           && x.IsDeleted == false)
                           .Select(x => new CandidateVM()
                           {
                               CandidateID = x.CandidateID,
                               Name = x.Name,
                               Gender = x.Gender,
                               PartyID = x.PartyID,
                               PartyEnglishName = x.Party.Title,
                               PartyUrduName = x.Party.UrduTitle,
                               ImageURL = x.ImageURL
                           }).ToList();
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
                            _et.CandidateEnglishNames = _candidate.EnglishNames;
                            _et.CandidateUrduNames = _candidate.UrduNames;
                            _et.CandidatePartyEnglishName = _candidate.PartyEnglishName;
                            _et.CandidatePartyUrduName = _candidate.PartyUrduName;
                        }
                        if (CandidatesList != null && CandidatesList.Count > 0)
                        {
                            _et.Candidates = CandidatesList;
                        }
                    }
                }
                var mappedVM = _mapper.Map<List<ElectionTemplate>, List<ElectionTemplateVM>>(electionTemplates);
                if (mappedVM.Count > 0)
                {
                    foreach (var ElectionTemplate in mappedVM)
                    {
                        ElectionTemplate.AssemblyTypeEnglishName = ElectionTemplate.AssemblyType.Title;
                        ElectionTemplate.AssemblyTypeUrduName = ElectionTemplate.AssemblyType.UrduTitle;
                        ElectionTemplate.AssemblyTypeShortEnglishName = ElectionTemplate.AssemblyType.ShortTitle;
                        ElectionTemplate.AssemblyTypeShortUrduName = ElectionTemplate.AssemblyType.ShortUrduTitle;
                        ElectionTemplate.ConstituencyEnglishName = ElectionTemplate.Constituency.Title;
                        ElectionTemplate.ConstituencyUrduName = ElectionTemplate.Constituency.UrduTitle;
                        ElectionTemplate.FullConstituencyEnglishName = ElectionTemplate.Constituency.FullConstituencyEnglishName;
                        ElectionTemplate.FullConstituencyUrduName = ElectionTemplate.Constituency.FullConstituencyUrduName;
                    }
                    var SRsp = new ResponseBaseModel<ElectionTemplateVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Election Templates Found",
                        ResponseObject = new ElectionTemplateVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<ElectionTemplateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new ElectionTemplateVMListRsp()
                    {
                        VMResponse = new List<ElectionTemplateVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ElectionTemplateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add Election Template
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add(ElectionTemplateVM Model)
        {
            try
            {
                if (Model.MultipleCandidatesIDs.Count > 1)
                {
                    Model.CandidatesIDs = String.Join(",", Model.MultipleCandidatesIDs);
                }
                else if (Model.MultipleCandidatesIDs.Count == 1)
                {
                    Model.CandidatesIDs = (Model.MultipleCandidatesIDs.FirstOrDefault()).ToString();
                }
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                var ElectionTemplate = _mapper.Map<ElectionTemplate>(Model);
                _dbContext.ElectionTemplates.Add(ElectionTemplate);
                await _dbContext.SaveChangesAsync();
                var mappedVM = _mapper.Map<ElectionTemplateVM>(ElectionTemplate);
                var SRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Added",
                    ResponseObject = new ElectionTemplateVMRsp()
                    {
                        VMResponse = mappedVM
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Election Template
        [HttpPut]
        [Authorize]

        public async Task<IActionResult> Update(ElectionTemplateVM Model)
        {
            try
            {
                if (Model.MultipleCandidatesIDs.Count > 1)
                {
                    Model.CandidatesIDs = String.Join(",", Model.MultipleCandidatesIDs);
                }
                else if (Model.MultipleCandidatesIDs.Count == 1)
                {
                    Model.CandidatesIDs = (Model.MultipleCandidatesIDs.FirstOrDefault()).ToString();
                }
                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                var ElectionTemplate = _mapper.Map<ElectionTemplate>(Model);
                _dbContext.Entry(ElectionTemplate).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var mappedVM = _mapper.Map<ElectionTemplateVM>(ElectionTemplate);
                var SRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Updated",
                    ResponseObject = new ElectionTemplateVMRsp()
                    {
                        VMResponse = mappedVM
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Delete Election Template
        [HttpGet("Delete/{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var electionTemplate = _dbContext.ElectionTemplates.FirstOrDefault(x => x.ElectionTemplateID == id && x.IsDeleted == false);
                if (electionTemplate == null)
                {
                    var NFRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                electionTemplate.DeletedByUserID = UserID;
                electionTemplate.DeletedDateTime = DateTime.UtcNow;
                electionTemplate.IsDeleted = true;
                _dbContext.Entry(electionTemplate).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Deleted",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Election Template By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            try
            {
                var electionTemplate = _dbContext.ElectionTemplates
                    .Include(x => x.AssemblyType)
                    .Include(x => x.Constituency)
                    .Include(x => x.ResultTemplates)
                    .AsNoTracking().FirstOrDefault(x => x.ElectionTemplateID == id && x.IsDeleted == false);
                if (electionTemplate == null)
                {
                    var NFRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                if (electionTemplate.CandidatesIDs.Contains(","))
                {
                    var MultipleCandidateIDs = electionTemplate.CandidatesIDs.Split(",");
                    var CandidateNames = _dbContext.Candidates
                        .Include(x => x.Party)
                        .Where(x => MultipleCandidateIDs.Contains(x.CandidateID.ToString()) && x.IsDeleted == false)
                        .Select(x => new
                        {
                            EnglishNames = x.Name,
                            UrduNames = x.UrduName,
                            PartyEnglishName = x.Party.Title,
                            PartyUrduName = x.Party.UrduTitle,
                            PartyNameCandidateNameEnglish = x.Party.Title + "~" + x.Name,
                            PartyNameCandidateNameUrdu = x.Party.UrduTitle + "~" + x.UrduName + "_" + x.Gender,
                            CandidateImages = x.Gender + "___" + x.ImageURL,
                        }).ToList();
                    if (CandidateNames != null && CandidateNames.Count > 1)
                    {
                        electionTemplate.CandidateEnglishNames = String.Join(",", CandidateNames.Select(x => x.EnglishNames));
                        electionTemplate.CandidateUrduNames = String.Join(",", CandidateNames.Select(x => x.UrduNames));
                        electionTemplate.CandidatePartyEnglishName = String.Join(",", CandidateNames.Select(x => x.PartyEnglishName));
                        electionTemplate.CandidatePartyUrduName = String.Join(",", CandidateNames.Select(x => x.PartyUrduName));
                        electionTemplate.PartyNameCandidateNameEnglish = String.Join(",", CandidateNames.Select(x => x.PartyNameCandidateNameEnglish));
                        electionTemplate.PartyNameCandidateNameUrdu = String.Join(",", CandidateNames.Select(x => x.PartyNameCandidateNameUrdu));
                        electionTemplate.CandidateImages = String.Join(",", CandidateNames.Select(x => x.CandidateImages));
                    }
                }
                else
                {
                    var CandidateID = Convert.ToInt32(electionTemplate.CandidatesIDs);
                    var _candidate = _dbContext.Candidates.Where(x => x.IsDeleted == false && x.CandidateID == CandidateID).Select(x => new
                    {
                        EnglishNames = x.Name,
                        UrduNames = x.UrduName,
                        PartyEnglishName = x.Party.Title,
                        PartyUrduName = x.Party.UrduTitle,
                        PartyNameCandidateNameEnglish = x.Party.Title + "~" + x.Name,
                        PartyNameCandidateNameUrdu = x.Party.UrduTitle + "~" + x.UrduName + "_" + x.Gender,
                        CandidateImages = x.Gender + "___" + x.ImageURL,
                    })
                        .FirstOrDefault();
                    if (_candidate != null)
                    {
                        electionTemplate.CandidateEnglishNames = _candidate.EnglishNames;
                        electionTemplate.CandidateUrduNames = _candidate.UrduNames;
                        electionTemplate.CandidatePartyEnglishName = _candidate.PartyEnglishName;
                        electionTemplate.CandidatePartyUrduName = _candidate.PartyUrduName;
                        electionTemplate.PartyNameCandidateNameEnglish = _candidate.PartyNameCandidateNameEnglish;
                        electionTemplate.PartyNameCandidateNameUrdu = _candidate.PartyNameCandidateNameUrdu;
                        electionTemplate.CandidateImages = _candidate.CandidateImages;
                    }
                }
                electionTemplate.MultipleCandidatesIDs = new List<int>();
                if ((electionTemplate.CandidatesIDs.Contains(",")))
                {
                    var MultipleCandidateIDs = electionTemplate.CandidatesIDs.Split(",").ToList();
                    if (MultipleCandidateIDs != null)
                    {
                        foreach (var _candidateID in MultipleCandidateIDs)
                        {
                            electionTemplate.MultipleCandidatesIDs.Add(Convert.ToInt32(_candidateID));
                        }
                    }
                }
                else
                {
                    var CandidateID = Convert.ToInt32(electionTemplate.CandidatesIDs);
                    electionTemplate.MultipleCandidatesIDs.Add(CandidateID);

                }
                var candidateList = new List<CandidateVM>();
                if (electionTemplate.MultipleCandidatesIDs != null && electionTemplate.MultipleCandidatesIDs.Count > 0)
                {
                    var candidatesList = _dbContext.Candidates.Where(x => electionTemplate.MultipleCandidatesIDs.Contains(x.CandidateID)
                    && x.IsDeleted == false).ToList();
                    candidateList = _mapper.Map<List<Candidate>, List<CandidateVM>>(candidatesList);
                }
                var mappedVM = _mapper.Map<ElectionTemplateVM>(electionTemplate);
                mappedVM.Candidates = candidateList;
                mappedVM.AssemblyTypeEnglishName = mappedVM.AssemblyType.Title;
                mappedVM.AssemblyTypeUrduName = mappedVM.AssemblyType.UrduTitle;
                mappedVM.AssemblyTypeShortEnglishName = mappedVM.AssemblyType.ShortTitle;
                mappedVM.AssemblyTypeShortUrduName = mappedVM.AssemblyType.ShortUrduTitle;
                mappedVM.ConstituencyEnglishName = mappedVM.Constituency.Title;
                mappedVM.ConstituencyUrduName = mappedVM.Constituency.UrduTitle;
                mappedVM.FullConstituencyEnglishName = mappedVM.Constituency.FullConstituencyEnglishName;
                mappedVM.FullConstituencyUrduName = mappedVM.Constituency.FullConstituencyUrduName;
                var SRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new ElectionTemplateVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ElectionTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Currrent Template For Current Election Template
        [HttpGet("GetResultTemplateForElectionTemplate/{id}")]
        public async Task<IActionResult> GetResultTemplateForElectionTemplate(int id)
        {
            var currentResultTemplatesForElectionTemplate = _dbContext.ResultTemplates
                .Include(x => x.Candidate)
                .ThenInclude(x => x.Party)
                .AsNoTracking()
                .Where(x => x.IsDeleted == false
                && x.ElectionTemplateID == id)
                .Select(x => new CandidateVM()
                {
                    CandidateID = x.CandidateID,
                    Name = x.Candidate.Name,
                    UrduName = x.Candidate.UrduName,
                    Gender = x.Candidate.Gender,
                    PartyUrduName = x.Candidate.Party.ShortUrduTitle,
                    NoOfVotes = x.NoOfVotes,
                    IsLeading = x.IsLeading,
                    IsRunnerUp = x.IsRunnerUp,
                    IsWinner = x.IsWinner
                })
                .AsNoTracking()
                .ToList();
            var mappedVm = _mapper.Map<List<CandidateVM>>(currentResultTemplatesForElectionTemplate);
            var RSP = new ResponseBaseModel<CandidateVMListRsp>();
            if (mappedVm.Count == 0)
            {
                RSP = new ResponseBaseModel<CandidateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = "No Result Template For Election Template",
                    ResponseObject = new CandidateVMListRsp()
                    {
                        VMResponse = new List<CandidateVM>()
                    }
                };
                return NotFound(RSP);
            }
            else
            {
                RSP = new ResponseBaseModel<CandidateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{mappedVm.Count} Result Templates For Election Template",
                    ResponseObject = new CandidateVMListRsp()
                    {
                        VMResponse = mappedVm
                    }
                };
                return Ok(RSP);
            }
        }
        //Add Or  Election Result Template
        [HttpPost("AddOrUpdateElectionTemplate")]
        [Authorize]
        public async Task<IActionResult> AddOrUpdateElectionTemplate(ResultTemplateVMReq Model)
        {
            try
            {
                int ElectionTemplateID = 0;
                if (Model.VMRequest != null && Model.VMRequest.Count > 0)
                {
                    ElectionTemplateID = Model.VMRequest.FirstOrDefault().ElectionTemplateID;
                    if (ElectionTemplateID != 0)
                    {
                        var Rsp = new ResponseBaseModel<ResultTemplateVMListRsp>();
                        var existingET = _dbContext.ElectionTemplates.Where(x => x.IsDeleted == false
                        && x.ElectionTemplateID == ElectionTemplateID).AsNoTracking()
                        .FirstOrDefault();
                        if (existingET != null
                            && existingET.ResultPollingStations != Model.ResultPollingStations)
                        {
                            existingET.TotalPollingStations = Model.TotalPollingStations;
                            existingET.ResultPollingStations = Model.ResultPollingStations;
                            existingET.UpdatedDateTime = DateTime.UtcNow;
                            existingET.UpdatedByUserID = UserID;
                            _dbContext.ChangeTracker.Clear();
                            _dbContext.Entry(existingET).State = EntityState.Modified;
                            await _dbContext.SaveChangesAsync();
                        }
                        ;
                        foreach (var _Model in Model.VMRequest)
                        {

                            var existingResultTemplate = _dbContext.ResultTemplates
                                .Include(x => x.Candidate)
                                .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.Constituency)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.AssemblyType)
                                    .Where(x => x.ElectionTemplateID == ElectionTemplateID
                                    && x.CandidateID == _Model.CandidateID
                                    && x.IsDeleted == false).AsNoTracking().FirstOrDefault();
                            if (existingResultTemplate != null)
                            {
                                if (_Model.NoOfVotes != existingResultTemplate.NoOfVotes)
                                {
                                    existingResultTemplate.NoOfVotes = _Model.NoOfVotes;
                                    existingResultTemplate.UpdatedByUserID = UserID;
                                    existingResultTemplate.UpdatedDateTime = DateTime.UtcNow;
                                    var resultTemplateHistory = new ResultTemplateHistory()
                                    {
                                        ResultTemplateID = existingResultTemplate.ResultTemplateID,
                                        Description = $"Number Of votes changed from {existingResultTemplate.NoOfVotes} " +
                                        $"to {_Model.NoOfVotes} for candidate {_Model.CandidateName} " +
                                        $"in {existingResultTemplate.ElectionTemplate.AssemblyType.Title} constituency : {existingResultTemplate.ElectionTemplate.AssemblyType.ShortTitle} {existingResultTemplate.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                        CreatedByUserID = UserID,
                                        CreatedDateTime = DateTime.UtcNow,
                                    };
                                    _dbContext.ChangeTracker.Clear();
                                    _dbContext.Entry(existingResultTemplate).State = EntityState.Modified;
                                    _dbContext.ResultTemplateHistories.Add(resultTemplateHistory);
                                    await _dbContext.SaveChangesAsync();
                                    var mappedUpdatedVM = _mapper.Map<ResultTemplateVM>(existingResultTemplate);
                                }
                            }
                            else
                            {
                                _Model.CreatedByUserID = UserID;
                                _Model.CreatedDateTime = DateTime.UtcNow;
                                var ResultTemplate = new ResultTemplate()
                                {
                                    ElectionTemplateID = _Model.ElectionTemplateID,
                                    CandidateID = (int)_Model.CandidateID,
                                    CreatedByUserID = UserID,
                                    CreatedDateTime = DateTime.UtcNow,
                                    NoOfVotes = _Model.NoOfVotes,
                                };
                                _dbContext.ResultTemplates.Add(ResultTemplate);
                                await _dbContext.SaveChangesAsync();
                                var addedResultTemplate = _dbContext.ResultTemplates
                                    .Include(x => x.Candidate)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.Constituency)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.AssemblyType)
                                    .Where(x => x.ElectionTemplateID == ElectionTemplateID
                                    && x.ResultTemplateID == ResultTemplate.ResultTemplateID
                                    && x.IsDeleted == false).AsNoTracking().FirstOrDefault();
                                if (addedResultTemplate != null)
                                {
                                    var resultTemplateHistory = new ResultTemplateHistory()
                                    {
                                        ResultTemplateID = addedResultTemplate.ResultTemplateID,
                                        Description = $"Result template added for candidate {_Model.CandidateName} with {_Model.NoOfVotes} votes",
                                        CreatedByUserID = UserID,
                                        CreatedDateTime = DateTime.UtcNow,
                                    };
                                    _dbContext.ResultTemplateHistories.Add(resultTemplateHistory);
                                    await _dbContext.SaveChangesAsync();
                                }
                            }
                            var mappedAddedVM = _mapper.Map<ResultTemplateVM>(_Model);
                            var resultTemplateLists = _dbContext.ResultTemplates
                                    .Include(x => x.Candidate)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.Constituency)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.AssemblyType)
                                    .Where(x => x.ElectionTemplateID == ElectionTemplateID
                                    && x.IsDeleted == false)
                                    .OrderByDescending(x => x.NoOfVotes)
                                    .AsNoTracking()
                                    .ToList();
                            var resultTemplateVMList = _mapper.Map<List<ResultTemplate>, List<ResultTemplateVM>>(resultTemplateLists);
                            if (resultTemplateLists != null || resultTemplateLists.Count > 0)
                            {
                                var leadingCandidate = resultTemplateLists.FirstOrDefault();
                                var leadingCandidateToBeRemoved = resultTemplateLists.Where(x => x.IsLeading == true).FirstOrDefault();
                                if (leadingCandidateToBeRemoved != null)
                                {
                                    leadingCandidateToBeRemoved.IsLeading = false;
                                    leadingCandidateToBeRemoved.UpdatedByUserID = UserID;
                                    leadingCandidateToBeRemoved.UpdatedDateTime = DateTime.UtcNow;
                                    _dbContext.ChangeTracker.Clear();
                                    _dbContext.Entry(leadingCandidateToBeRemoved).State = EntityState.Modified;
                                    await _dbContext.SaveChangesAsync();
                                    var resultTemplateHistory = new ResultTemplateHistory()
                                    {
                                        ResultTemplateID = leadingCandidateToBeRemoved.ResultTemplateID,
                                        Description = $"{leadingCandidateToBeRemoved.Candidate.Name} removed as a leading candidate " +
                                        $"standing on {leadingCandidateToBeRemoved.NoOfVotes} votes in {leadingCandidateToBeRemoved.ElectionTemplate.AssemblyType.Title} constituency : {leadingCandidateToBeRemoved.ElectionTemplate.AssemblyType.ShortTitle} {leadingCandidateToBeRemoved.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                        CreatedByUserID = UserID,
                                        CreatedDateTime = DateTime.UtcNow,
                                    };
                                    _dbContext.ResultTemplateHistories.Add(resultTemplateHistory);
                                    await _dbContext.SaveChangesAsync();
                                }
                                if (leadingCandidate != null)
                                {
                                    leadingCandidate.IsLeading = true;
                                    leadingCandidate.UpdatedByUserID = UserID;
                                    leadingCandidate.UpdatedDateTime = DateTime.UtcNow;
                                    _dbContext.ChangeTracker.Clear();
                                    _dbContext.Entry(leadingCandidate).State = EntityState.Modified;
                                    await _dbContext.SaveChangesAsync();
                                    _dbContext.ResultTemplateHistories.Add(new ResultTemplateHistory()
                                    {
                                        ResultTemplateID = leadingCandidate.ResultTemplateID,
                                        Description = $"{leadingCandidate.Candidate.Name} added as a leading candidate " +
                                        $"standing on {leadingCandidate.NoOfVotes} votes in {leadingCandidate.ElectionTemplate.AssemblyType.Title} " +
                                        $"constituency : {leadingCandidate.ElectionTemplate.AssemblyType.ShortTitle} {leadingCandidate.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                        CreatedByUserID = UserID,
                                        CreatedDateTime = DateTime.UtcNow,
                                    });
                                    await _dbContext.SaveChangesAsync();
                                }
                                var runnerUpCandidate = resultTemplateLists.Skip(1).FirstOrDefault();
                                var runnerUpCandidateToBeRemoved = resultTemplateLists.Where(x => x.IsRunnerUp == true).FirstOrDefault();
                                if (runnerUpCandidateToBeRemoved != null)
                                {
                                    runnerUpCandidateToBeRemoved.IsRunnerUp = false;
                                    runnerUpCandidateToBeRemoved.UpdatedByUserID = UserID;
                                    runnerUpCandidateToBeRemoved.UpdatedDateTime = DateTime.UtcNow;
                                    _dbContext.ChangeTracker.Clear();
                                    _dbContext.Entry(runnerUpCandidateToBeRemoved).State = EntityState.Modified;
                                    await _dbContext.SaveChangesAsync();
                                    var resultTemplateHistory = new ResultTemplateHistory()
                                    {
                                        ResultTemplateID = runnerUpCandidateToBeRemoved.ResultTemplateID,
                                        Description = $"{runnerUpCandidateToBeRemoved.Candidate.Name} removed as a runner up candidate " +
                                        $"standing on {runnerUpCandidateToBeRemoved.NoOfVotes} votes in {runnerUpCandidateToBeRemoved.ElectionTemplate.AssemblyType.Title} " +
                                        $"constituency : {runnerUpCandidateToBeRemoved.ElectionTemplate.AssemblyType.ShortTitle} {runnerUpCandidateToBeRemoved.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                        CreatedByUserID = UserID,
                                        CreatedDateTime = DateTime.UtcNow,
                                    };
                                    _dbContext.ResultTemplateHistories.Add(resultTemplateHistory);
                                    await _dbContext.SaveChangesAsync();
                                }
                                if (runnerUpCandidate != null)
                                {
                                    runnerUpCandidate.IsRunnerUp = true;
                                    runnerUpCandidate.UpdatedByUserID = UserID;
                                    runnerUpCandidate.UpdatedDateTime = DateTime.UtcNow;
                                    _dbContext.ChangeTracker.Clear();
                                    _dbContext.Entry(runnerUpCandidate).State = EntityState.Modified;
                                    await _dbContext.SaveChangesAsync();
                                    _dbContext.ResultTemplateHistories.Add(new ResultTemplateHistory()
                                    {
                                        ResultTemplateID = runnerUpCandidate.ResultTemplateID,
                                        Description = $"{runnerUpCandidate.Candidate.Name} added as a runner up candidate " +
                                        $"standing on {runnerUpCandidate.NoOfVotes} votes in {runnerUpCandidate.ElectionTemplate.AssemblyType.Title} " +
                                        $"constituency : {runnerUpCandidate.ElectionTemplate.AssemblyType.ShortTitle} {runnerUpCandidate.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                        CreatedByUserID = UserID,
                                        CreatedDateTime = DateTime.UtcNow,
                                    });
                                    await _dbContext.SaveChangesAsync();
                                }
                                var mappedRsltTemplateList = _mapper.Map<List<ResultTemplate>, List<ResultTemplateVM>>(resultTemplateLists);
                            }
                        }
                        var existingWiningCandidate = _dbContext.ResultTemplates
                                    .Include(x => x.Candidate)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.Constituency)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.AssemblyType)
                                    .Where(x => x.ElectionTemplateID == ElectionTemplateID
                                            && x.IsWinner == true
                                            && x.IsDeleted == false)
                                    .AsNoTracking()
                                    .FirstOrDefault();
                        if (existingWiningCandidate != null)
                        {
                            existingWiningCandidate.IsWinner = false;
                            existingWiningCandidate.UpdatedByUserID = UserID;
                            existingWiningCandidate.UpdatedDateTime = DateTime.UtcNow;
                            _dbContext.ChangeTracker.Clear();
                            _dbContext.Entry(existingWiningCandidate).State = EntityState.Modified;
                            await _dbContext.SaveChangesAsync();
                            _dbContext.ResultTemplateHistories.Add(new ResultTemplateHistory()
                            {
                                ResultTemplateID = existingWiningCandidate.ResultTemplateID,
                                Description = $"{existingWiningCandidate.Candidate.Name} removed as a winning candidate " +
                                 $"standing on {existingWiningCandidate.NoOfVotes} votes in {existingWiningCandidate.ElectionTemplate.AssemblyType.Title} " +
                                        $"constituency : {existingWiningCandidate.ElectionTemplate.AssemblyType.ShortTitle} {existingWiningCandidate.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                CreatedByUserID = UserID,
                                CreatedDateTime = DateTime.UtcNow
                            });
                            await _dbContext.SaveChangesAsync();
                        }
                        var WinningCandidate = _dbContext.ResultTemplates
                                    .Include(x => x.Candidate)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.Constituency)
                                    .Include(x => x.ElectionTemplate)
                                    .ThenInclude(x => x.AssemblyType)
                                    .Where(x => x.ElectionTemplateID == ElectionTemplateID
                            && x.CandidateID == Model.WinningCandidateID
                             && x.IsDeleted == false)
                                    .FirstOrDefault();
                        if (WinningCandidate != null)
                        {
                            WinningCandidate.IsWinner = true;
                            WinningCandidate.UpdatedByUserID = UserID;
                            WinningCandidate.UpdatedDateTime = DateTime.UtcNow;
                            _dbContext.ChangeTracker.Clear();
                            _dbContext.Entry(WinningCandidate).State = EntityState.Modified;
                            await _dbContext.SaveChangesAsync();
                            _dbContext.ResultTemplateHistories.Add(new ResultTemplateHistory()
                            {
                                ResultTemplateID = WinningCandidate.ResultTemplateID,
                                Description = $"{WinningCandidate.Candidate.Name} added as a winning candidate " +
                                 $"standing on {WinningCandidate.NoOfVotes} votes in {WinningCandidate.ElectionTemplate.AssemblyType.Title} " +
                                        $"constituency : {WinningCandidate.ElectionTemplate.AssemblyType.ShortTitle} {WinningCandidate.ElectionTemplate.Constituency.FullConstituencyEnglishName}",
                                CreatedByUserID = UserID,
                                CreatedDateTime = DateTime.UtcNow
                            });
                            await _dbContext.SaveChangesAsync();
                        }
                        Rsp = new ResponseBaseModel<ResultTemplateVMListRsp>()
                        {
                            Message = $"Result Templates Added or Updated",
                            StatusCode = System.Net.HttpStatusCode.OK,
                            ResponseObject = new ResultTemplateVMListRsp()
                            {
                                VMResponse = new List<ResultTemplateVM>()
                            }
                        };
                        return Ok(Rsp);
                    }
                }
                var NFRsp = new ResponseBaseModel<ResultTemplateVMListRsp>()
                {
                    Message = "Result Template Not Found or Invalid Election Template ID",
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    ResponseObject = null
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {
                var TRsp = new ResponseBaseModel<ResultTemplateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in AddOrUpdateElectionTemplate in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Remove Winning Candidate
        [HttpGet("RemoveWinner/{electionTemplateID}/{candidateID}")]
        [Authorize]
        public async Task<IActionResult> RemoveWinningCandidate(int electionTemplateID, int candidateID)
        {
            try
            {
                var winningCandidateTemplate = _dbContext.ResultTemplates
                    .AsNoTracking()
                    .FirstOrDefault(x =>
                x.ElectionTemplateID == electionTemplateID &&
                x.CandidateID == candidateID
                && x.IsWinner == true
                && x.IsDeleted == false);
                if (winningCandidateTemplate == null)
                {
                    var NFRsp = new ResponseBaseModel<ResultTemplateVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No Candidate or Template Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                winningCandidateTemplate.IsWinner = false;
                winningCandidateTemplate.UpdatedByUserID = UserID;
                winningCandidateTemplate.UpdatedDateTime = DateTime.UtcNow;
                _dbContext.ChangeTracker.Clear();
                _dbContext.Entry(winningCandidateTemplate).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<ResultTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"Candidate Successfully Removed as Winner",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ResultTemplateVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in RemoveWinningCandidate in ElectionTemplateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Result History for a specific Election Template
        [HttpGet("ResultHistory/{electionTemplateId:int}")]
        public async Task<IActionResult> GetResultHistory(int electionTemplateId)
        {
            var history = await _dbContext.ResultTemplateHistories
                .Include(h => h.ResultTemplate)
                    .ThenInclude(rt => rt.Candidate)
                .Include(h => h.CreatedByUser)
                .Where(h => !h.IsDeleted && h.ResultTemplate.ElectionTemplateID == electionTemplateId)
                .OrderByDescending(h => h.CreatedDateTime)
                .Take(25)
                .Select(h => new
                {
                    CandidateName = h.ResultTemplate.Candidate.Name,
                    h.Description,
                    UpdatedBy = h.CreatedByUser != null ? h.CreatedByUser.FirstName + " " + h.CreatedByUser.LastName : "System",
                    h.CreatedDateTime
                })
                .AsNoTracking()
                .ToListAsync();

            return Ok(history);
        }
    }
}

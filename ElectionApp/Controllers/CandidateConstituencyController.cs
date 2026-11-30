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
    public class CandidateConstituencyController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int UserID;
        public CandidateConstituencyController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            UserID = Convert.ToInt32(_httpContextAccessor.HttpContext.User.FindFirst("UserID").Value);
        }
        //Add Candidate Constituency
        [HttpPost]
        public async Task<IActionResult> Add(CandidateConstituencyVM Model)
        {
            try
            {
                Model.CreatedByUserID = UserID;
                Model.CreatedDateTime = DateTime.UtcNow;
                if (Model.MultipleCandidateIDs.Count > 1)
                {
                    Model.CandidatesIDs = String.Join(",", Model.MultipleCandidateIDs);
                }
                else
                {
                    Model.CandidatesIDs = (Model.MultipleCandidateIDs.FirstOrDefault()).ToString();
                }
                var existingCandidateConstituency = _dbContext.CandidateConstituenciesMappings.FirstOrDefault(x => x.ConstituencyID == Model.ConstituencyID
                && x.AssemblyTypeID == Model.AssemblyTypeID);
                if (existingCandidateConstituency == null)
                {
                    var candidateConstituency = _mapper.Map<CandidateConstituency>(Model);
                    _dbContext.CandidateConstituenciesMappings.Add(candidateConstituency);
                    await _dbContext.SaveChangesAsync();
                    var newlyMappedEntity = _mapper.Map<CandidateConstituencyVM>(candidateConstituency);
                    var SucessRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                    {
                        Message = $"Candidate Constituency Successfully Added",
                        StatusCode = System.Net.HttpStatusCode.OK,
                        ResponseObject = new CandidateConstituencyVMRsp()
                        {
                            VMResponse = newlyMappedEntity
                        },
                    };
                    return Ok(SucessRsp);
                }
                else
                {
                    var ConflictRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                    {
                        Message = $"Candidate Constituency Already Exists",
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        ResponseObject = new CandidateConstituencyVMRsp()
                        {
                            VMResponse = new CandidateConstituencyVM()
                        },
                    };
                    return Conflict(ConflictRsp);
                }

            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in CandidateConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get All Candidates Constituencies
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var CandidatesList = new List<CandidateVM>();
                var candidateConstituencies = _dbContext.CandidateConstituenciesMappings
                    .Where(x => x.IsDeleted == false)
                    .Include(X => X.Constituency).Include(x => x.AssemblyType)
                    .OrderBy(x => x.AssemblyTypeID).AsNoTracking().ToList();
                foreach (var _candidateConstituency in candidateConstituencies)
                {
                    if (_candidateConstituency.CandidatesIDs.Contains(","))
                    {
                        var MultipleCandidateIDs = _candidateConstituency.CandidatesIDs.Split(",");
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
                            _candidateConstituency.Candidates = CandidatesList;
                        }
                    }
                    else
                    {
                        var CandidateID = Convert.ToInt32(_candidateConstituency.CandidatesIDs);
                        var _candidate = _dbContext.Candidates.Where(x => x.IsDeleted == false && x.CandidateID == CandidateID).Select(x => new
                        {
                            EnglishNames = x.Name,
                            UrduNames = x.UrduName,
                            PartyEnglishName = x.Party.Title,
                            PartyUrduName = x.Party.UrduTitle
                        })
                            .FirstOrDefault();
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
                        if (_candidate != null)
                        {
                            _candidateConstituency.CandidateEnglishNames = _candidate.EnglishNames;
                            _candidateConstituency.CandidateUrduNames = _candidate.UrduNames;
                            _candidateConstituency.CandidatePartyEnglishName = _candidate.PartyEnglishName;
                            _candidateConstituency.CandidatePartyUrduName = _candidate.PartyUrduName;
                        }
                        if (CandidatesList != null && CandidatesList.Count > 0)
                        {
                            _candidateConstituency.Candidates = CandidatesList;
                        }
                    }
                }
                var mappedVM = _mapper.Map<List<CandidateConstituency>, List<CandidateConstituencyVM>>(candidateConstituencies);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<CandidateConstituencyVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Mappings Found",
                        ResponseObject = new CandidateConstituencyVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<CandidateConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No Mapping Found",
                    ResponseObject = new CandidateConstituencyVMListRsp()
                    {
                        VMResponse = new List<CandidateConstituencyVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in CandidateConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update Candidates Constituencies
        [HttpPut]
        public async Task<IActionResult> Update(CandidateConstituencyVM Model)
        {
            try
            {
                Model.UpdatedByUserID = UserID;
                Model.UpdatedDateTime = DateTime.UtcNow;
                if (Model.MultipleCandidateIDs.Count > 1)
                {
                    Model.CandidatesIDs = String.Join(",", Model.MultipleCandidateIDs);
                }
                else
                {
                    Model.CandidatesIDs = (Model.MultipleCandidateIDs.FirstOrDefault()).ToString();
                }
                var existingCandidateConstituency = _dbContext.CandidateConstituenciesMappings.FirstOrDefault(x => x.CandidateConstituencyID != Model.CandidateConstituencyID
                && x.ConstituencyID == Model.ConstituencyID
                && x.AssemblyTypeID == Model.AssemblyTypeID
                && x.IsDeleted == false);
                if (existingCandidateConstituency == null)
                {
                    var candidateConstituency = _mapper.Map<CandidateConstituency>(Model);
                    _dbContext.Entry(candidateConstituency).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var newlyMappedEntity = _mapper.Map<CandidateConstituencyVM>(candidateConstituency);
                    var SucessRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                    {
                        Message = $"Candidate Constituency Successfully Updated",
                        StatusCode = System.Net.HttpStatusCode.OK,
                        ResponseObject = new CandidateConstituencyVMRsp()
                        {
                            VMResponse = newlyMappedEntity
                        },
                    };
                    return Ok(SucessRsp);
                }
                else
                {
                    var ConflictRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                    {
                        Message = $"Candidate Constituency Already Exists",
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        ResponseObject = new CandidateConstituencyVMRsp()
                        {
                            VMResponse = new CandidateConstituencyVM()
                        },
                    };
                    return Conflict(ConflictRsp);
                }

            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in CandidateConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Delete Candidates Constituencies
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var candidate = _dbContext.CandidateConstituenciesMappings.FirstOrDefault(x => x.CandidateConstituencyID == id && x.IsDeleted == false);
                if (candidate == null)
                {
                    var NFRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No Candidate Constituency Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                candidate.DeletedByUserID = UserID;
                candidate.DeletedDateTime = DateTime.UtcNow;
                candidate.IsDeleted = true;
                _dbContext.Entry(candidate).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"Candidate Constituency Successfully Deleted",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in CandidateConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Candidate Const By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            try
            {
                var candidateConstituency = _dbContext.CandidateConstituenciesMappings.AsNoTracking().FirstOrDefault(x => x.CandidateConstituencyID == id && x.IsDeleted == false);
                if (candidateConstituency == null)
                {
                    var NFRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No Candidate Constituency Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                candidateConstituency.MultipleCandidateIDs = new List<int>();
                if ((candidateConstituency.CandidatesIDs.Contains(",")))
                {
                    var MultipleCandidateIDs = candidateConstituency.CandidatesIDs.Split(",").ToList();
                    if (MultipleCandidateIDs != null)
                    {
                        foreach (var _candidateID in MultipleCandidateIDs)
                        {
                            candidateConstituency.MultipleCandidateIDs.Add(Convert.ToInt32(_candidateID));
                        }
                    }
                }
                else
                {
                    var CandidateID = Convert.ToInt32(candidateConstituency.CandidatesIDs);
                    candidateConstituency.MultipleCandidateIDs.Add(CandidateID);

                }
                var mappedVM = _mapper.Map<CandidateConstituencyVM>(candidateConstituency);
                var SRsp = new ResponseBaseModel<CandidateConstituencyVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"Candidate Constituency Found",
                    ResponseObject = new CandidateConstituencyVMRsp()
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
                    Message = $"Error occured in GetByID in CandidateConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Constituencies By Assembly Type ID
        [HttpGet("Constituencies/{id}")]
        public async Task<IActionResult> GetConstituenciesByAssemblyTypeID(int id)
        {
            try
            {
                var Constituency = _dbContext.CandidateConstituenciesMappings.AsNoTracking().Where(x => x.AssemblyTypeID == id
                && x.IsDeleted == false)
                    .Select(x => x.Constituency).ToList();
                if (Constituency.Count == 0)
                {
                    var NFRsp = new ResponseBaseModel<ConstituencyVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No Constituency Found Against This Assembly Type",
                        ResponseObject = new ConstituencyVMListRsp()
                        {
                            VMResponse = new List<ConstituencyVM>()
                        }
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<List<Constituency>, List<ConstituencyVM>>(Constituency);
                var SRsp = new ResponseBaseModel<ConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{Constituency.Count} Constituencies Found Against This Assembly Type",
                    ResponseObject = new ConstituencyVMListRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<ConstituencyVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetConstituenciesByAssemblyTypeID in CandidateController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get Candidates By Constituency ID
        [HttpGet("Candidates/{id}/{AssemblyID}")]
        public async Task<IActionResult> GetCandidatesByConstituencyID(int id, int AssemblyID)
        {
            try
            {
                var candidateids = _dbContext.CandidateConstituenciesMappings.AsNoTracking().Where(x => x.ConstituencyID == id
                && x.AssemblyTypeID == AssemblyID
                && x.IsDeleted == false).Select(x => x.CandidatesIDs).ToList();
                if (candidateids.Count == 0)
                {
                    var NFRsp = new ResponseBaseModel<ConstituencyVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No  Candidates Found Against This Constituency",
                        ResponseObject = new ConstituencyVMListRsp()
                        {
                            VMResponse = new List<ConstituencyVM>()
                        }
                    };
                    return NotFound(NFRsp);
                }
                var candidateIDs = new List<int>();
                foreach (var multiplecandidatesIDs in candidateids)
                {
                    if (multiplecandidatesIDs.Contains(","))
                    {
                        foreach (var candidateID in multiplecandidatesIDs.Split(","))
                        {
                            candidateIDs.Add(Convert.ToInt32(candidateID));
                        }
                    }
                    else
                    {
                        var CandidateID = Convert.ToInt32(multiplecandidatesIDs);
                        candidateIDs.Add(CandidateID);
                    }
                }
                var Candidates = new List<Candidate>();
                if (candidateIDs != null)
                {
                    Candidates = _dbContext.Candidates.Where(x => x.IsDeleted == false && candidateIDs.Contains(x.CandidateID)).ToList();
                }
                var mappedVM = _mapper.Map<List<Candidate>, List<CandidateVM>>(Candidates);
                var SRsp = new ResponseBaseModel<CandidateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{Candidates.Count} Candidates Found Against This Constituency",
                    ResponseObject = new CandidateVMListRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<CandidateVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetCandidatesByConstituencyID in CandidateConstituencyController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

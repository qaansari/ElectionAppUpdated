using ElectionApp.Models;
using ElectionApp.ViewModels;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Syncfusion.Blazor.RichTextEditor;

namespace ElectionApp.Helpers
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly ILogger<DashboardService> _logger;
        private readonly IMemoryCache _cache;
        private const string AssemblyTypesCacheKey = "dash:assemblytypes";
        private const string PartiesCacheKey = "dash:parties";
        private const string ElectionsCacheKey = "dash:elections";
        private static readonly TimeSpan RefCacheDuration = TimeSpan.FromMinutes(30);
        public DashboardService(AppDbContext db, IMapper mapper, ILogger<DashboardService> logger, IMemoryCache cache)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
            _cache = cache;
        }

        public async Task<DashbaordVM> GetSummaryAsync()
        {
            try
            {
                return new DashbaordVM
                {
                    TotalCandidates = await _db.Candidates.CountAsync(x => !x.IsDeleted),
                    TotalConstituencies = await _db.Constituencies.CountAsync(x => !x.IsDeleted)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetSummaryAsync in DashboardService");
                return new DashbaordVM();
            }
        }

        public async Task<List<AssemblyTypeVM>> GetAssemblyTypesAsync()
        {
            try
            {
                return await _cache.GetOrCreateAsync(AssemblyTypesCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = RefCacheDuration;
                var items = await _db.AssemblyTypes
                    .Where(x => !x.IsDeleted)
                    .OrderBy(x => x.Title)
                    .ToListAsync();
                return _mapper.Map<List<AssemblyTypeVM>>(items);
            }) ?? new List<AssemblyTypeVM>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetAssemblyTypesAsync in DashboardService");
                return new List<AssemblyTypeVM>();
            }
        }

        public async Task<List<PartyVM>> GetPartiesAsync()
        {
            try
            {
                return await _cache.GetOrCreateAsync(PartiesCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = RefCacheDuration;
                var items = await _db.Parties
                    .Where(x => !x.IsDeleted)
                    .OrderBy(x => x.Title)
                    .ToListAsync();
                return _mapper.Map<List<PartyVM>>(items);
            }) ?? new List<PartyVM>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetPartiesAsync in DashboardService");
                return new List<PartyVM>();
            }
        }

        public async Task<List<ElectionVM>> GetElectionsAsync()
        {
            try
            {
                return await _cache.GetOrCreateAsync(ElectionsCacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = RefCacheDuration;
                    var items = await _db.Elections
                        .Where(x => !x.IsDeleted)
                        .OrderByDescending(x => x.ElectionDate)
                        .ToListAsync();
                    return _mapper.Map<List<ElectionVM>>(items);
                }) ?? new List<ElectionVM>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetElectionsAsync in DashboardService");
                return new List<ElectionVM>();
            }
        }

        public async Task<List<DashboardConstituencyVM>> GetConstituenciesDataAsync(DashboardFilterRequest? filter = null)
        {
            try
            {
                filter ??= new DashboardFilterRequest();

                // 1. Server-side filtered base query (geography + assembly type)
                var query = _db.CandidateConstituenciesMappings
                    .Include(x => x.AssemblyType)
                    .Include(x => x.Constituency)
                        .ThenInclude(c => c.City)
                            .ThenInclude(ci => ci.ProvinceState)
                    .Include(x => x.Constituency)
                        .ThenInclude(c => c.City)
                            .ThenInclude(ci => ci.Country)
                    .Where(x => !x.IsDeleted);

                if (filter.AssemblyTypeID.HasValue && filter.AssemblyTypeID.Value > 0)
                    query = query.Where(x => x.AssemblyTypeID == filter.AssemblyTypeID.Value);

                if (filter.CityID.HasValue && filter.CityID.Value > 0)
                    query = query.Where(x => x.Constituency.CityID == filter.CityID.Value);
                else if (filter.ProvinceStateID.HasValue && filter.ProvinceStateID.Value > 0)
                    query = query.Where(x => x.Constituency.City != null && x.Constituency.City.ProvinceStateID == filter.ProvinceStateID.Value);
                else if (filter.CountryID.HasValue && filter.CountryID.Value > 0)
                    query = query.Where(x => x.Constituency.City != null && x.Constituency.City.CountryID == filter.CountryID.Value);

                var mappings = await query
                    .OrderBy(x => x.ConstituencyID)
                    .ToListAsync();

                if (mappings.Count == 0)
                    return new List<DashboardConstituencyVM>();

                var constituencyIds = mappings.Select(m => m.ConstituencyID).Distinct().ToList();
                var mappingIds = mappings.Select(m => m.CandidateConstituencyID).Distinct().ToList();

                // 2. Batch-load ElectionTemplates (filtered by ElectionID if specified)
                var templateQuery = _db.ElectionTemplates
                    .Where(x => !x.IsDeleted && constituencyIds.Contains(x.ConstituencyID));

                if (filter.ElectionID.HasValue && filter.ElectionID.Value > 0)
                    templateQuery = templateQuery.Where(x => x.ElectionID == filter.ElectionID.Value);

                var templates = await templateQuery.ToListAsync();
                var templateLookup = templates
                    .GroupBy(t => (t.ConstituencyID, t.AssemblyTypeID))
                    .ToDictionary(g => g.Key, g => g.First());

                var templateIds = templates.Select(t => t.ElectionTemplateID).Distinct().ToList();

                // 3. Batch-load normalized CandidateConstituencyItems (fallback to CandidatesIDs if needed)
                var junctionItems = await _db.CandidateConstituencyItems
                    .Where(x => mappingIds.Contains(x.CandidateConstituencyID))
                    .ToListAsync();

                var candidateIdsByMapping = junctionItems
                    .GroupBy(x => x.CandidateConstituencyID)
                    .ToDictionary(g => g.Key, g => g.Select(i => i.CandidateID).Distinct().ToList());

                // Collect all candidate IDs (including any legacy comma-separated rows not yet in junction)
                var allCandidateIds = new HashSet<int>(junctionItems.Select(x => x.CandidateID));
                foreach (var m in mappings)
                {
                    if (!candidateIdsByMapping.ContainsKey(m.CandidateConstituencyID) && !string.IsNullOrWhiteSpace(m.CandidatesIDs))
                    {
                        var parsed = m.CandidatesIDs
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(s => int.TryParse(s, out var id) ? id : 0)
                            .Where(id => id > 0)
                            .Distinct()
                            .ToList();
                        candidateIdsByMapping[m.CandidateConstituencyID] = parsed;
                        foreach (var id in parsed) allCandidateIds.Add(id);
                    }
                }

                var candidatesDict = await _db.Candidates
                    .Include(x => x.Party)
                    .Where(x => !x.IsDeleted && allCandidateIds.Contains(x.CandidateID))
                    .ToDictionaryAsync(x => x.CandidateID);

                // 4. Batch-load ResultTemplates for all matched ElectionTemplates
                var resultTemplates = await _db.ResultTemplates
                    .Where(x => !x.IsDeleted && templateIds.Contains(x.ElectionTemplateID))
                    .ToListAsync();

                var resultLookup = resultTemplates
                    .GroupBy(r => (r.ElectionTemplateID, r.CandidateID))
                    .ToDictionary(g => g.Key, g => g.First());

                // 5. Assemble VMs and apply Party / ResultStatus / SearchText filters
                var results = new List<DashboardConstituencyVM>();
                var search = filter.SearchText?.Trim();

                foreach (var m in mappings)
                {
                    templateLookup.TryGetValue((m.ConstituencyID, m.AssemblyTypeID), out var et);
                    var electionTemplateId = et?.ElectionTemplateID ?? 0;

                    // If filtering by ElectionID and this mapping has no template in that election, skip
                    if (filter.ElectionID.HasValue && filter.ElectionID.Value > 0 && electionTemplateId == 0)
                        continue;

                    candidateIdsByMapping.TryGetValue(m.CandidateConstituencyID, out var candIds);
                    candIds ??= new List<int>();

                    var mappedCandidates = candIds
                        .Where(id => candidatesDict.ContainsKey(id))
                        .Select(id => candidatesDict[id])
                        .ToList();

                    // Filter by PartyID if selected
                    if (filter.PartyID.HasValue && filter.PartyID.Value > 0 &&
                        !mappedCandidates.Any(c => c.PartyID == filter.PartyID.Value))
                        continue;

                    var candidateVMs = new List<CandidateVM>();
                    foreach (var c in mappedCandidates)
                    {
                        resultLookup.TryGetValue((electionTemplateId, c.CandidateID), out var rt);
                        if (rt != null)
                        {
                            candidateVMs.Add(new CandidateVM
                            {
                                CandidateID = c.CandidateID,
                                Name = c.Name,
                                UrduName = c.UrduName,
                                Gender = c.Gender,
                                NoOfVotes = rt.NoOfVotes,
                                IsLeading = rt.IsLeading,
                                IsRunnerUp = rt.IsRunnerUp,
                                IsWinner = rt.IsWinner,
                                ImageURL = c.ImageURL,
                                PartyEnglishName = c.Party?.Title,
                                UpdatedDateTime = rt.UpdatedDateTime
                            });
                        }
                    }

                    // Filter by ResultStatus
                    var hasWinner = candidateVMs.Any(c => c.IsWinner);
                    var hasLeading = candidateVMs.Any(c => c.IsLeading || c.NoOfVotes > 0);
                    if (filter.ResultStatus == "WinnerDeclared" && !hasWinner) continue;
                    if (filter.ResultStatus == "Leading" && (hasWinner || !hasLeading)) continue;
                    if (filter.ResultStatus == "Pending" && (hasWinner || hasLeading)) continue;

                    var vm = _mapper.Map<DashboardConstituencyVM>(m);
                    vm.ElectionTemplateID = electionTemplateId;
                    vm.TotalPollingStations = et?.TotalPollingStations ?? 0;
                    vm.ResultPollingStations = et?.ResultPollingStations ?? 0;
                    vm.Candidates = candidateVMs;
                    vm.CandidateEnglishNames = string.Join(",", mappedCandidates.Select(c => c.Name));
                    vm.CandidateUrduNames = string.Join(",", mappedCandidates.Select(c => c.UrduName));
                    vm.CandidatePartyEnglishName = string.Join(",", mappedCandidates.Select(c => c.Party?.Title ?? ""));
                    vm.CandidatePartyUrduName = string.Join(",", mappedCandidates.Select(c => c.Party?.UrduTitle ?? ""));

                    // Filter by SearchText across Constituency, Candidate, and Party (English & Urdu)
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        var matchesSearch =
                            vm.CandidatesConstituenciesFullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                            vm.CandidatesConstituenciesNameWithAssemblyType.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                            (vm.Constituency?.UrduTitle?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                            (vm.Constituency?.CityName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                            (vm.CandidateEnglishNames?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                            (vm.CandidateUrduNames?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                            (vm.CandidatePartyEnglishName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                            (vm.CandidatePartyUrduName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);

                        if (!matchesSearch) continue;
                    }

                    results.Add(vm);
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetConstituenciesDataAsync in DashboardService");
                return new List<DashboardConstituencyVM>();
            }
        }
    }
}

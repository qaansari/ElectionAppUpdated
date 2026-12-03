using ElectionApp.Models;
using ElectionApp.ViewModels;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ElectionApp.Helpers
{
    public class GeographyService : IGeographyService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ILogger<GeographyService> _logger;

        private const string CountriesCacheKey = "geo:countries";
        private const string ProvincesCacheKey = "geo:provinces";
        private const string CitiesCacheKey = "geo:cities";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

        public GeographyService(AppDbContext db, IMapper mapper, IMemoryCache cache, ILogger<GeographyService> logger)
        {
            _db = db;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }

        // ---------------- COUNTRIES ----------------
        public async Task<List<CountryVM>> GetCountriesAsync(bool onlyActive = false)
        {
            try
            {
                var list = await _cache.GetOrCreateAsync(CountriesCacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    var items = await _db.Countries
                        .Where(x => !x.IsDeleted)
                        .OrderBy(x => x.Name)
                        .ToListAsync();
                    return _mapper.Map<List<CountryVM>>(items);
                }) ?? new List<CountryVM>();

                return onlyActive ? list.Where(x => x.IsActive).ToList() : list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetCountriesAsync in GeographyService");
                return new List<CountryVM>();
            }
        }

        public async Task<(bool Success, string Message, CountryVM? Data)> SaveCountryAsync(CountryVM model, int userId)
        {
            try
            {
                var name = model.Name?.Trim() ?? string.Empty;
                var iso = model.IsoCode?.Trim().ToUpperInvariant() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(iso))
                    return (false, "Country Name and ISO Code are required.", null);

                var duplicate = await _db.Countries.AnyAsync(x =>
                    !x.IsDeleted && x.CountryID != model.CountryID &&
                    (x.Name == name || x.IsoCode == iso));
                if (duplicate)
                    return (false, "A country with the same Name or ISO Code already exists.", null);

                if (model.CountryID == 0)
                {
                    var entity = new Country
                    {
                        Name = name,
                        UrduName = model.UrduName?.Trim(),
                        IsoCode = iso,
                        IsActive = model.IsActive,
                        CreatedByUserID = userId,
                        CreatedDateTime = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    _db.Countries.Add(entity);
                    await _db.SaveChangesAsync();
                    _cache.Remove(CountriesCacheKey);
                    return (true, "Country added successfully.", _mapper.Map<CountryVM>(entity));
                }
                else
                {
                    var entity = await _db.Countries.AsTracking()
                        .FirstOrDefaultAsync(x => x.CountryID == model.CountryID && !x.IsDeleted);
                    if (entity == null)
                        return (false, "Country not found.", null);

                    entity.Name = name;
                    entity.UrduName = model.UrduName?.Trim();
                    entity.IsoCode = iso;
                    entity.IsActive = model.IsActive;
                    entity.UpdatedByUserID = userId;
                    entity.UpdatedDateTime = DateTime.UtcNow;

                    await _db.SaveChangesAsync();
                    InvalidateAllGeoCache();
                    return (true, "Country updated successfully.", _mapper.Map<CountryVM>(entity));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in SaveCountryAsync in GeographyService");
                return (false, $"Error occured in SaveCountryAsync due to {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message)> DeleteCountryAsync(int countryId, int userId)
        {
            try
            {
                var entity = await _db.Countries.AsTracking()
                    .FirstOrDefaultAsync(x => x.CountryID == countryId && !x.IsDeleted);
                if (entity == null)
                    return (false, "Country not found.");

                entity.IsDeleted = true;
                entity.DeletedByUserID = userId;
                entity.DeletedDateTime = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                InvalidateAllGeoCache();
                return (true, "Country deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in DeleteCountryAsync in GeographyService");
                return (false, $"Error occured in DeleteCountryAsync due to {ex.Message}");
            }
        }

        // ---------------- PROVINCES / STATES ----------------
        public async Task<List<ProvinceStateVM>> GetProvinceStatesAsync(int? countryId = null)
        {
            try
            {
                var list = await _cache.GetOrCreateAsync(ProvincesCacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    var items = await _db.ProvinceStates
                        .Include(x => x.Country)
                        .Where(x => !x.IsDeleted)
                        .OrderBy(x => x.Name)
                        .ToListAsync();
                    return _mapper.Map<List<ProvinceStateVM>>(items);
                }) ?? new List<ProvinceStateVM>();

                return countryId.HasValue && countryId.Value > 0
                    ? list.Where(x => x.CountryID == countryId.Value).ToList()
                    : list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetProvinceStatesAsync in GeographyService");
                return new List<ProvinceStateVM>();
            }
        }

        public async Task<(bool Success, string Message, ProvinceStateVM? Data)> SaveProvinceStateAsync(ProvinceStateVM model, int userId)
        {
            try
            {
                var name = model.Name?.Trim() ?? string.Empty;
                if (model.CountryID <= 0 || string.IsNullOrWhiteSpace(name))
                    return (false, "Country and Province/State Name are required.", null);

                var duplicate = await _db.ProvinceStates.AnyAsync(x =>
                    !x.IsDeleted && x.ProvinceStateID != model.ProvinceStateID &&
                    x.CountryID == model.CountryID && x.Name == name);
                if (duplicate)
                    return (false, "This Province/State already exists in the selected country.", null);

                if (model.ProvinceStateID == 0)
                {
                    var entity = new ProvinceState
                    {
                        CountryID = model.CountryID,
                        Name = name,
                        UrduName = model.UrduName?.Trim(),
                        ShortCode = model.ShortCode?.Trim().ToUpperInvariant(),
                        CreatedByUserID = userId,
                        CreatedDateTime = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    _db.ProvinceStates.Add(entity);
                    await _db.SaveChangesAsync();
                    InvalidateAllGeoCache();
                    return (true, "Province/State added successfully.", _mapper.Map<ProvinceStateVM>(entity));
                }
                else
                {
                    var entity = await _db.ProvinceStates.AsTracking()
                        .FirstOrDefaultAsync(x => x.ProvinceStateID == model.ProvinceStateID && !x.IsDeleted);
                    if (entity == null)
                        return (false, "Province/State not found.", null);

                    entity.CountryID = model.CountryID;
                    entity.Name = name;
                    entity.UrduName = model.UrduName?.Trim();
                    entity.ShortCode = model.ShortCode?.Trim().ToUpperInvariant();
                    entity.UpdatedByUserID = userId;
                    entity.UpdatedDateTime = DateTime.UtcNow;

                    await _db.SaveChangesAsync();
                    InvalidateAllGeoCache();
                    return (true, "Province/State updated successfully.", _mapper.Map<ProvinceStateVM>(entity));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in SaveProvinceStateAsync in GeographyService");
                return (false, $"Error occured in SaveProvinceStateAsync due to {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message)> DeleteProvinceStateAsync(int provinceStateId, int userId)
        {
            try
            {
                var entity = await _db.ProvinceStates.AsTracking()
                    .FirstOrDefaultAsync(x => x.ProvinceStateID == provinceStateId && !x.IsDeleted);
                if (entity == null)
                    return (false, "Province/State not found.");

                entity.IsDeleted = true;
                entity.DeletedByUserID = userId;
                entity.DeletedDateTime = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                InvalidateAllGeoCache();
                return (true, "Province/State deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in DeleteProvinceStateAsync in GeographyService");
                return (false, $"Error occured in DeleteProvinceStateAsync due to {ex.Message}");
            }
        }

        // ---------------- CITIES ----------------
        public async Task<List<CityVM>> GetCitiesAsync(int? countryId = null, int? provinceStateId = null)
        {
            try
            {
                var list = await _cache.GetOrCreateAsync(CitiesCacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    var items = await _db.Cities
                        .Include(x => x.Country)
                        .Include(x => x.ProvinceState)
                        .Where(x => !x.IsDeleted)
                        .OrderBy(x => x.Name)
                        .ToListAsync();
                    return _mapper.Map<List<CityVM>>(items);
                }) ?? new List<CityVM>();

                IEnumerable<CityVM> query = list;
                if (countryId.HasValue && countryId.Value > 0)
                    query = query.Where(x => x.CountryID == countryId.Value);
                if (provinceStateId.HasValue && provinceStateId.Value > 0)
                    query = query.Where(x => x.ProvinceStateID == provinceStateId.Value);

                return query.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in GetCitiesAsync in GeographyService");
                return new List<CityVM>();
            }
        }

        public async Task<(bool Success, string Message, CityVM? Data)> SaveCityAsync(CityVM model, int userId)
        {
            try
            {
                var name = model.Name?.Trim() ?? string.Empty;
                if (model.CountryID <= 0 || string.IsNullOrWhiteSpace(name))
                    return (false, "Country and City Name are required.", null);

                var duplicate = await _db.Cities.AnyAsync(x =>
                    !x.IsDeleted && x.CityID != model.CityID &&
                    x.CountryID == model.CountryID &&
                    x.ProvinceStateID == model.ProvinceStateID &&
                    x.Name == name);
                if (duplicate)
                    return (false, "This City already exists in the selected location.", null);

                if (model.CityID == 0)
                {
                    var entity = new City
                    {
                        CountryID = model.CountryID,
                        ProvinceStateID = model.ProvinceStateID,
                        Name = name,
                        UrduName = model.UrduName?.Trim(),
                        CreatedByUserID = userId,
                        CreatedDateTime = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    _db.Cities.Add(entity);
                    await _db.SaveChangesAsync();
                    _cache.Remove(CitiesCacheKey);
                    return (true, "City added successfully.", _mapper.Map<CityVM>(entity));
                }
                else
                {
                    var entity = await _db.Cities.AsTracking()
                        .FirstOrDefaultAsync(x => x.CityID == model.CityID && !x.IsDeleted);
                    if (entity == null)
                        return (false, "City not found.", null);

                    entity.CountryID = model.CountryID;
                    entity.ProvinceStateID = model.ProvinceStateID;
                    entity.Name = name;
                    entity.UrduName = model.UrduName?.Trim();
                    entity.UpdatedByUserID = userId;
                    entity.UpdatedDateTime = DateTime.UtcNow;

                    await _db.SaveChangesAsync();
                    _cache.Remove(CitiesCacheKey);
                    return (true, "City updated successfully.", _mapper.Map<CityVM>(entity));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in SaveCityAsync in GeographyService");
                return (false, $"Error occured in SaveCityAsync due to {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message)> DeleteCityAsync(int cityId, int userId)
        {
            try
            {
                var entity = await _db.Cities.AsTracking()
                    .FirstOrDefaultAsync(x => x.CityID == cityId && !x.IsDeleted);
                if (entity == null)
                    return (false, "City not found.");

                entity.IsDeleted = true;
                entity.DeletedByUserID = userId;
                entity.DeletedDateTime = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                _cache.Remove(CitiesCacheKey);
                return (true, "City deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured in DeleteCityAsync in GeographyService");
                return (false, $"Error occured in DeleteCityAsync due to {ex.Message}");
            }
        }

        private void InvalidateAllGeoCache()
        {
            _cache.Remove(CountriesCacheKey);
            _cache.Remove(ProvincesCacheKey);
            _cache.Remove(CitiesCacheKey);
        }
    }
}

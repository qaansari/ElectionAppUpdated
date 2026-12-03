using ElectionApp.ViewModels;

namespace ElectionApp.Helpers
{
    public interface IGeographyService
    {
        Task<List<CountryVM>> GetCountriesAsync(bool onlyActive = false);
        Task<(bool Success, string Message, CountryVM? Data)> SaveCountryAsync(CountryVM model, int userId);
        Task<(bool Success, string Message)> DeleteCountryAsync(int countryId, int userId);

        Task<List<ProvinceStateVM>> GetProvinceStatesAsync(int? countryId = null);
        Task<(bool Success, string Message, ProvinceStateVM? Data)> SaveProvinceStateAsync(ProvinceStateVM model, int userId);
        Task<(bool Success, string Message)> DeleteProvinceStateAsync(int provinceStateId, int userId);

        Task<List<CityVM>> GetCitiesAsync(int? countryId = null, int? provinceStateId = null);
        Task<(bool Success, string Message, CityVM? Data)> SaveCityAsync(CityVM model, int userId);
        Task<(bool Success, string Message)> DeleteCityAsync(int cityId, int userId);
    }
}
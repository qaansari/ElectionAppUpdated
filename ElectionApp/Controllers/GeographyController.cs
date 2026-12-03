using ElectionApp.Helpers;
using ElectionApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ElectionApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GeographyController : ControllerBase
    {
        private readonly IGeographyService _geoService;

        public GeographyController(IGeographyService geoService)
        {
            _geoService = geoService;
        }

        private int CurrentUserId =>
            int.TryParse(User.FindFirst("UserID")?.Value, out var id) ? id : 1;

        [HttpGet("countries")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCountries([FromQuery] bool onlyActive = false)
        {
            try
            {
                var data = await _geoService.GetCountriesAsync(onlyActive);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<List<CountryVM>>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetCountries in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpPost("countries")]
        public async Task<IActionResult> SaveCountry([FromBody] CountryVM model)
        {
            try
            {
                var result = await _geoService.SaveCountryAsync(model, CurrentUserId);
                return result.Success ? Ok(result.Data) : BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<CountryVM>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in SaveCountry in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpDelete("countries/{id:int}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            try
            {
                var result = await _geoService.DeleteCountryAsync(id, CurrentUserId);
                return result.Success ? Ok(result.Message) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<CountryVM>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in DeleteCountry in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpGet("provinces")]
        [AllowAnonymous]
        public async Task<IActionResult> GetProvinces([FromQuery] int? countryId = null)
        {
            try
            {
                var data = await _geoService.GetProvinceStatesAsync(countryId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<List<ProvinceStateVM>>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetProvinces in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpPost("provinces")]
        public async Task<IActionResult> SaveProvince([FromBody] ProvinceStateVM model)
        {
            try
            {
                var result = await _geoService.SaveProvinceStateAsync(model, CurrentUserId);
                return result.Success ? Ok(result.Data) : BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<ProvinceStateVM>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in SaveProvince in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpDelete("provinces/{id:int}")]
        public async Task<IActionResult> DeleteProvince(int id)
        {
            try
            {
                var result = await _geoService.DeleteProvinceStateAsync(id, CurrentUserId);
                return result.Success ? Ok(result.Message) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<ProvinceStateVM>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in DeleteProvince in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpGet("cities")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCities([FromQuery] int? countryId = null, [FromQuery] int? provinceStateId = null)
        {
            try
            {
                var data = await _geoService.GetCitiesAsync(countryId, provinceStateId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<List<CityVM>>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetCities in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpPost("cities")]
        public async Task<IActionResult> SaveCity([FromBody] CityVM model)
        {
            try
            {
                var result = await _geoService.SaveCityAsync(model, CurrentUserId);
                return result.Success ? Ok(result.Data) : BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<CityVM>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in SaveCity in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }

        [HttpDelete("cities/{id:int}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            try
            {
                var result = await _geoService.DeleteCityAsync(id, CurrentUserId);
                return result.Success ? Ok(result.Message) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseBaseModel<CityVM>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = $"Error occured in DeleteCity in GeographyController due to {ex}",
                    ResponseObject = null
                });
            }
        }
    }
}

using Blazored.LocalStorage;
using ElectionApp.Helpers.Services;
using ElectionApp.ViewModels;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ElectionApp.Helpers
{
    public class CustomJwtService
    {
        private readonly IConfiguration _config;
        private readonly ILocalStorageService _localStorageService;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly UserSessionService _userSessionService;

        public CustomJwtService(
            IConfiguration config,
            ILocalStorageService localStorageService,
            AuthenticationStateProvider authenticationStateProvider,
            UserSessionService userSessionService)
        {
            _config = config;
            _localStorageService = localStorageService;
            _authenticationStateProvider = authenticationStateProvider;
            _userSessionService = userSessionService;
        }
        public async Task UpdateClaims(JwtSecurityToken existingToken, string userFullName, string EmailAddress, int RoleID, string RoleTitle)
        {
            try
            {
                // Retrieve the existing claims from the current JWT token
                var existingClaims = existingToken.Claims.ToList();
                // Retrieve the existing values from the claims
                var userId = existingClaims.FirstOrDefault(c => c.Type == "UserID")?.Value;
                var name = existingClaims.FirstOrDefault(c => c.Type == "FullName")?.Value;
                var email = existingClaims.FirstOrDefault(c => c.Type == "Email")?.Value;
                var roleID = existingClaims.FirstOrDefault(c => c.Type == "RoleID")?.Value;
                var roleTitle = existingClaims.FirstOrDefault(c => c.Type == "RoleTitle")?.Value;
                // Create an instance of ClaimVM with the existing values
                var claimVM = new ClaimsVM
                {
                    UserID = string.IsNullOrEmpty(userId) ? 0 : int.Parse(userId),
                    FullName = name,
                    Email = email,
                    RoleID = string.IsNullOrEmpty(roleID) ? 0 : int.Parse(userId),
                    RoleTitle = roleTitle,
                };
                claimVM.FullName = userFullName;
                claimVM.Email = EmailAddress;
                claimVM.RoleID = RoleID;
                claimVM.RoleTitle = RoleTitle;
                // Remove all existing claims
                existingClaims.RemoveAll(c => true);
                // Add the updated claims to the existing claims
                existingClaims.Add(new Claim("UserID", claimVM.UserID.ToString()));
                existingClaims.Add(new Claim("FullName", claimVM.FullName));
                existingClaims.Add(new Claim("Email", claimVM.Email));
                existingClaims.Add(new Claim("RoleID", claimVM.RoleID.ToString()));
                existingClaims.Add(new Claim("RoleTitle", claimVM.RoleTitle));
                // Create a new token with the updated claims and other properties
                var updatedToken = new JwtSecurityToken(
                    existingToken.Issuer,
                    existingToken.Issuer,
                    existingClaims,
                    existingToken.ValidFrom,
                    existingToken.ValidTo,
                    existingToken.SigningCredentials
                );
                // Update the jwtToken with the new JWT token
                var token = generateJwt(claimVM);
                _userSessionService.SetToken(token);
                await _localStorageService.SetItemAsStringAsync("TokenKey", token);
                await _authenticationStateProvider.GetAuthenticationStateAsync();
            }
            catch (Exception ex)
            {

                throw new Exception($"Error occured in UpdateClaims in CustomJwtService due to {ex}");
            }
        }
        public string generateJwt(ClaimsVM claimVM)
        {
            try
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
                //If you've had the login module, you can also use the real user information here
                var claims = new List<Claim>
            {
                new Claim("UserID", claimVM.UserID.ToString()),
                new Claim("FullName", claimVM.FullName),
                new Claim("Email", claimVM.Email),
                new Claim("RoleID", claimVM.RoleID.ToString()),
                new Claim("RoleTitle", claimVM.RoleTitle),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
                var token = new JwtSecurityToken(_config["Jwt:Issuer"],
                    _config["Jwt:Issuer"],
                    claims,
                    expires: DateTime.Now.AddMinutes(120),
                    signingCredentials: credentials);
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occured in generateJwt in CustomJwtService due to {ex}");
            }
        }
    }
}

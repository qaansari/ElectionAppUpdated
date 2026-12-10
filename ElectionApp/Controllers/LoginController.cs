using ElectionApp.Helpers;
using ElectionApp.Models;
using ElectionApp.ViewModels;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ElectionApp.Controllers
{
    [Route("api")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly string title = "Login";
        private readonly CustomJwtService _customJwtService;
        public LoginController(AppDbContext dbContext, IMapper mapper,CustomJwtService customJwtService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _customJwtService = customJwtService;
        }
        [HttpPost("Login")]
        public async Task<IActionResult> LoginUser(LoginVM loginVM)
        {
            try
            {
                var hashedPassword = loginVM.Password.HashWithSalt();
                var user = _dbContext.Users.Include(x => x.Role).FirstOrDefault(x => x.EmailAddress == loginVM.Email && x.Password == hashedPassword && x.IsDeleted == false);
                if (user == null)
                {
                    var NFRsp = new ResponseBaseModel<LoginVMRsp>
                    {
                        Message = $"Incorrect Email or Password",
                        StatusCode = HttpStatusCode.NotFound,
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var claimsVM = new ClaimsVM()
                {
                    UserID = user.UserID,
                    FullName = user.FullName,
                    Email = user.EmailAddress,
                    RoleID = user.RoleID,
                    RoleTitle = user.Role.Title,
                };
                var SucessRsp = new ResponseBaseModel<LoginVMRsp>()
                {
                    Message = $"Authentication Successful",
                    StatusCode = HttpStatusCode.OK,
                    ResponseObject = new LoginVMRsp()
                    {
                        UserID = user.UserID,
                        FullName = user.FullName,
                        Email = user.EmailAddress,
                        RoleID = user.RoleID,
                        RoleTitle = user.Role.Title,
                        AuthToken= _customJwtService.generateJwt(claimsVM)
                    }
                };
                return Ok(SucessRsp);
            }
            catch (Exception ex)
            {
                var TRsp = new ResponseBaseModel<LoginVMRsp>()
                {
                    Message = $"Error occurred in LoginUser in LoginController  due to {ex.Message}",
                    StatusCode = HttpStatusCode.BadRequest,
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }
}

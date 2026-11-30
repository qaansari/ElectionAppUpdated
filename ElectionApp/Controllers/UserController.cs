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
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly string title = "User";
        public UserController(AppDbContext dbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        //Get All Users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = _dbContext.Users.Include(x => x.Role).Where(x => x.IsDeleted == false).AsNoTracking().ToList();
                var mappedVM = _mapper.Map<List<User>, List<UserVM>>(users);
                if (mappedVM.Count > 0)
                {
                    var SRsp = new ResponseBaseModel<UserVMListRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{mappedVM.Count} Users Found",
                        ResponseObject = new UserVMListRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                var NFRsp = new ResponseBaseModel<UserVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Message = $"No {title} Found",
                    ResponseObject = new UserVMListRsp()
                    {
                        VMResponse = new List<UserVM>()
                    }
                };
                return NotFound(NFRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<UserVMListRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetAll in UserController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Add User
        [HttpPost]
        public async Task<IActionResult> Add(UserVM Model)
        {
            try
            {
                Model.Password = Model.Password.HashWithSalt();
                Model.CreatedDateTime = DateTime.UtcNow;
                var existingUser = _dbContext.Users.FirstOrDefault(x => x.IsDeleted == false && x.EmailAddress == Model.EmailAddress);
                if (existingUser == null)
                {
                    var user = _mapper.Map<User>(Model);
                    _dbContext.Users.Add(user);
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<UserVM>(user);
                    var SRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Added",
                        ResponseObject = new UserVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new UserVMRsp()
                        {
                            VMResponse = new UserVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Add in UserController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Update User
        [HttpPut]
        public async Task<IActionResult> Update(UserVM Model)
        {
            try
            {
                Model.UpdatedDateTime = DateTime.UtcNow;
                var existingUser = _dbContext.Users.FirstOrDefault(x => x.IsDeleted == false && x.UserID != Model.UserID && x.EmailAddress == Model.EmailAddress);
                if (existingUser == null)
                {
                    var user = _mapper.Map<User>(Model);
                    _dbContext.Entry(user).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<UserVM>(user);
                    var SRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"{title} Successfully Updated",
                        ResponseObject = new UserVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    var CRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.Conflict,
                        Message = $"{title} Already Exists",
                        ResponseObject = new UserVMRsp()
                        {
                            VMResponse = new UserVM()
                        }
                    };
                    return Conflict(CRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Update in UserController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Delete User
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = _dbContext.Users.FirstOrDefault(x => x.UserID == id && x.IsDeleted == false);
                if (user == null)
                {
                    var NFRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                user.DeletedDateTime = DateTime.UtcNow;
                user.IsDeleted = true;
                _dbContext.Entry(user).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                var SRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Successfully Deleted",
                    ResponseObject = null
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in Delete in UserController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Get User By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            try
            {
                var user = _dbContext.Users.Include(x => x.Role).AsNoTracking().FirstOrDefault(x => x.UserID == id && x.IsDeleted == false);
                if (user == null)
                {
                    var NFRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = null
                    };
                    return NotFound(NFRsp);
                }
                var mappedVM = _mapper.Map<UserVM>(user);
                var SRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = $"{title} Found",
                    ResponseObject = new UserVMRsp()
                    {
                        VMResponse = mappedVM,
                    }
                };
                return Ok(SRsp);
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in GetByID in UserController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
        //Change User Password
        [HttpPut("ChangePassword/{id}")]
        public async Task<IActionResult> ChangePassword(int id, ChangePasswordVM Model)
        {
            try
            {
                var user = _dbContext.Users.FirstOrDefault(x => x.IsDeleted == false && x.UserID != id);
                if (user != null)
                {
                    if (user.Password != Model.OldPassword.HashWithSalt())
                    {
                        var CRsp = new ResponseBaseModel<UserVMRsp>()
                        {
                            StatusCode = System.Net.HttpStatusCode.Conflict,
                            Message = $"Password does not match",
                            ResponseObject = null
                        };
                        return Conflict(CRsp);
                    }
                    user.Password = Model.NewPassword.HashWithSalt();
                    user.UpdatedDateTime = DateTime.UtcNow;
                    _dbContext.Entry(user).State = EntityState.Modified;
                    await _dbContext.SaveChangesAsync();
                    var mappedVM = _mapper.Map<UserVM>(user);
                    var SRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = $"Password Successfully Updated",
                        ResponseObject = new UserVMRsp()
                        {
                            VMResponse = mappedVM
                        }
                    };
                    return Ok(SRsp);
                }
                else
                {
                    var NFRsp = new ResponseBaseModel<UserVMRsp>()
                    {
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        Message = $"No {title} Found",
                        ResponseObject = new UserVMRsp()
                        {
                            VMResponse = new UserVM()
                        }
                    };
                    return NotFound(NFRsp);
                }
            }
            catch (Exception ex)
            {

                var TRsp = new ResponseBaseModel<UserVMRsp>()
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = $"Error occured in ChangePassword in UserController due to {ex}",
                    ResponseObject = null
                };
                return BadRequest(TRsp);
            }
        }
    }

}

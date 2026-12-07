using KASHOP.BLL;
using KASHOP.DAL.DTO.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) 
        {
            _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest Request)
        {
            var result = await _authService.RegisterAsync(Request);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(new { errors = result.Errors });
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest Request)
        {
            var result = await _authService.LoginAsync(Request);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(new { errors = result.Errors });
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId , [FromQuery] string token)
        {
            var result = await _authService.ConfirmEmailAsync(userId , token);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(new { errors = result.Errors });
        }

    }
}

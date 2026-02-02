using Amozeshgah.Appl.DTos;
using Amozeshgah.Appl.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Amozeshgah.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserControllers : ControllerBase
    {
        private readonly IUserRegisterService _registerUserSrvice;
        public UserControllers(IUserRegisterService registerUserSrvice)
        {
          _registerUserSrvice = registerUserSrvice;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            await _registerUserSrvice.RegisterAsync(dto);
            return Ok();
        }

    }
}

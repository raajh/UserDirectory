using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserDirectory.Application.DTO_s;
using UserDirectory.Application.Interfaces.services;

namespace UserDirectory.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        
        public UsersController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(
                await _service.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult>
            CreateUser(CreateUserDto dto)
        {
            return Ok(
                await _service.CreateAsync(dto));
        }
    }
}
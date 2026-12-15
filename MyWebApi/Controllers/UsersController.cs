using System.Security.Claims;
using DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserService usersService;
        ILogger<UsersController> logger;

        public UsersController(IUserService usersService, ILogger<UsersController> logger)
        {
            this.usersService = usersService;
            this.logger = logger;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<UserDTO>> Get(int id)
        {
            if (id != User.GetUserId())
                return Forbid();
            UserDTO? user = await usersService.GetUserById(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserDTO>> Post([FromBody] UserRegisterDTO newUser)
        {
            try
            {
                UserDTO user = await usersService.AddUser(newUser);
                logger.LogInformation("User {UserId} registered", user.UserId);
                return CreatedAtAction(nameof(Get), new { id = user.UserId }, user);
            }
            catch (WeakPasswordException e)
            {
                return WeakPasswordProblem(e);
            }
            catch (EmailTakenException e)
            {
                return Conflict(e.Message);
            }
        }

        // POST api/<UsersController>/login
        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login([FromBody] UserLoginDTO loginUser)
        {
            UserDTO? user = await usersService.Login(loginUser);
            if (user == null)
            {
                logger.LogWarning("Failed login attempt");
                return Unauthorized();
            }

            ClaimsIdentity identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())],
                CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
            logger.LogInformation("User {UserId} logged in", user.UserId);
            return Ok(user);
        }

        // POST api/<UsersController>/logout
        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return NoContent();
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<UserDTO>> Put(int id, [FromBody] UserUpdateDTO userToUpdate)
        {
            if (id != User.GetUserId())
                return Forbid();
            try
            {
                UserDTO? user = await usersService.UpdateUser(id, userToUpdate);
                if (user == null)
                    return NotFound();
                return Ok(user);
            }
            catch (WeakPasswordException e)
            {
                return WeakPasswordProblem(e);
            }
            catch (EmailTakenException e)
            {
                return Conflict(e.Message);
            }
        }

        // Same format as the DTO validation errors, so that the pages can display it.
        private ActionResult WeakPasswordProblem(WeakPasswordException exception)
        {
            ModelState.AddModelError(nameof(UserRegisterDTO.Password), exception.Message);
            return ValidationProblem(ModelState);
        }
    }
}

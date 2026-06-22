//using Microsoft.AspNetCore.Http;


using Microsoft.AspNetCore.Mvc;
using WebRestAPI.Application.DTOs.UsersDTOs;
using WebRestAPI.Application.Interfaces.Services;

namespace WebRestAPI.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IProductService _productService;

        public UsersController(
            IUserService userService,
            IProductService productService)
        {
            _userService = userService;
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var createdUser = await _userService.CreateUserAsync(dto);

            if (createdUser == null)
            {
                return Conflict("A user with this email already exists.");
            }

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = createdUser.Id },
                createdUser);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetProductsByUserId(int id)
        {
            var products = await _productService.GetProductsByUserIdAsync(id);

            if (products == null)
            {
                return NotFound("User not found.");
            }

            return Ok(products);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var updatedUser = await _userService.UpdateUserAsync(id, dto);

            if (updatedUser == null)
            {
                return NotFound();
            }

            return Ok(updatedUser);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var deleted = await _userService.DeleteUserAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
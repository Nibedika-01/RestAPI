using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userRepository.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto updateDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState); //valid input chaki nai check grcha

        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            return NotFound();

        // Check if email is taken by another user
        var existingUser = await _userRepository.GetByEmailAsync(updateDto.Email);
        if (existingUser != null && existingUser.Id != id)
            return BadRequest("Email already in use by another user");

        user.Username = updateDto.Username;
        user.Email = updateDto.Email;

        await _userRepository.UpdateAsync(user);
        return Ok(user);
    }

    [HttpDelete("{id}")] //api/user/{id}
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            return NotFound();

        await _userRepository.DeleteAsync(id);
        return Ok($"User with ID {id} deleted successfully");
    }

    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized("User ID not found in token");

        return Ok(new { Message = "Welcome to your dashboard!", UserId = userId });
    }
}
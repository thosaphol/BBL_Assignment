using dotnet_Assignment.Models;
using dotnet_Assignment.Repositories;
using dotnet_Assignment.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_Assignment.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserServices _userServices;
    private readonly ILogger<UsersController> _logger;
    private readonly Validation _validation;

    public UsersController(UserServices userServices,Validation validation, ILogger<UsersController> logger)
    {
        _userServices = userServices;
        _logger = logger;
        _validation = validation;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        var users = _userServices.GetAllUsers();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public ActionResult<User> GetById(long id)
    {
        var user = _userServices.GetUserById(id);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create([FromBody] UserRequest user)
    {
        if (!_validation.IsValidUser(user))
        {
            return BadRequest();
        }
        var created = _userServices.CreateUser(user);
        return StatusCode(201, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(long id, [FromBody] UserRequest updatedUser)
    {
        if (!_validation.IsValidUser(updatedUser))
        {
            return BadRequest();
        }
        var updated = _userServices.UpdateUser(id, updatedUser);
        if (!updated)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(long id)
    {
        var deleted = _userServices.DeleteUser(id);
        if (!deleted)
        {
            return NotFound();
        }

        return Ok();
    }
}
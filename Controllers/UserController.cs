
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Dtos;
using UserManagementAPI.Models;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repo;

    public UsersController(IUserRepository repo) => _repo = repo;

    // GET: /api/users?pageNumber=1&pageSize=25&sortBy=lastName&sortDir=asc
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<User>> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = "asc")
    {
        Func<User, object>? orderBy = sortBy?.ToLowerInvariant() switch
        {
            "firstname" => u => u.FirstName,
            "lastname" => u => u.LastName,
            "email" => u => u.Email,
            "department" => u => u.Department,
            "role" => u => u.Role,
            "active" => u => u.Active,
            _ => null
        };
        bool desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        var users = _repo.GetPaged(pageNumber, pageSize, orderBy, desc);

        Response.Headers["X-Page-Number"] = pageNumber.ToString();
        Response.Headers["X-Page-Size"] = pageSize.ToString();
        Response.Headers["X-Items-Returned"] = users.Count().ToString();

        return Ok(users);
    }

    // GET: /api/users/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> GetUserById(Guid id)
    {
        var user = _repo.GetById(id);
        if (user is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User not found",
                Detail = $"No user exists with id '{id}'.",
                Instance = HttpContext?.Request?.Path
            });
        }
        return Ok(user);
    }

    // POST: /api/users
    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<User> CreateUser([FromBody] CreateUserDto dto)
    {
        var firstName = (dto.FirstName ?? string.Empty).Trim();
        var lastName = (dto.LastName ?? string.Empty).Trim();
        var email = (dto.Email ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["Name"] = new[] { "First and last name must not be empty or whitespace." }
            }));

        if (_repo.ExistsByEmail(email))
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Email already exists",
                Detail = $"A user with email '{email}' already exists.",
                Instance = HttpContext?.Request?.Path
            });

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Department = (dto.Department ?? "General").Trim(),
            Role = (dto.Role ?? "Employee").Trim(),
            Active = dto.Active ?? true
        };

        var created = _repo.Add(user);
        return CreatedAtAction(nameof(GetUserById), new { id = created.Id }, created);
    }

    // PUT: /api/users/{id}
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult UpdateUser(Guid id, [FromBody] UpdateUserDto dto)
    {
        var existing = _repo.GetById(id);
        if (existing is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User not found",
                Detail = $"No user exists with id '{id}'.",
                Instance = HttpContext?.Request?.Path
            });
        }

        var firstName = (dto.FirstName ?? string.Empty).Trim();
        var lastName = (dto.LastName ?? string.Empty).Trim();
        var email = (dto.Email ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["Name"] = new[] { "First and last name must not be empty or whitespace." }
            }));

        if (!string.Equals(existing.Email, email, StringComparison.OrdinalIgnoreCase) &&
            _repo.ExistsByEmail(email))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Email already exists",
                Detail = $"Another user with email '{email}' already exists.",
                Instance = HttpContext?.Request?.Path
            });
        }

        var updated = existing with
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Department = string.IsNullOrWhiteSpace(dto.Department) ? existing.Department : dto.Department!.Trim(),
            Role = string.IsNullOrWhiteSpace(dto.Role) ? existing.Role : dto.Role!.Trim(),
            Active = dto.Active ?? existing.Active
        };

        var ok = _repo.Update(updated);
        return ok ? NoContent() : NotFound();
    }

    // DELETE: /api/users/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteUser(Guid id)
    {
        var ok = _repo.Delete(id);
        if (!ok)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User not found",
                Detail = $"No user exists with id '{id}'.",
                Instance = HttpContext?.Request?.Path
            });
        }
        return NoContent();
    }
}

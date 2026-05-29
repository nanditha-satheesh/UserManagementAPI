using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

/// <summary>
/// API Controller for managing user operations.
/// Provides RESTful endpoints for CRUD operations on users.
/// GitHub Copilot assisted in generating complete CRUD method implementations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    /// <summary>
    /// Initializes a new instance of UsersController with dependency injection.
    /// </summary>
    /// <param name="userService">The user service for business logic</param>
    /// <param name="logger">Logger instance for writing log messages</param>
    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all users from the system.
    /// </summary>
    /// <returns>A list of all users</returns>
    /// <response code="200">Returns the list of users</response>
    /// <example>
    /// GET /api/users
    /// Response: 200 OK
    /// [
    ///   {
    ///     "id": 1,
    ///     "name": "John Doe",
    ///     "email": "john.doe@example.com",
    ///     "age": 30
    ///   }
    /// ]
    /// </example>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
    {
        _logger.LogInformation("Fetching all users");
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Retrieves a specific user by their ID.
    /// </summary>
    /// <param name="id">The unique identifier of the user</param>
    /// <returns>The requested user</returns>
    /// <response code="200">Returns the requested user</response>
    /// <response code="404">If the user is not found</response>
    /// <example>
    /// GET /api/users/1
    /// Response: 200 OK
    /// {
    ///   "id": 1,
    ///   "name": "John Doe",
    ///   "email": "john.doe@example.com",
    ///   "age": 30
    /// }
    /// </example>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<User>> GetUserById(int id)
    {
        _logger.LogInformation("Fetching user with ID: {UserId}", id);
        
        var user = await _userService.GetUserByIdAsync(id);
        
        if (user == null)
        {
            _logger.LogWarning("User with ID {UserId} not found", id);
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        return Ok(user);
    }

    /// <summary>
    /// Creates a new user in the system.
    /// GitHub Copilot helped with validation and status code selection.
    /// </summary>
    /// <param name="user">The user object to create</param>
    /// <returns>The newly created user</returns>
    /// <response code="201">Returns the newly created user</response>
    /// <response code="400">If the user data is invalid</response>
    /// <example>
    /// POST /api/users
    /// Request Body:
    /// {
    ///   "name": "Alice Williams",
    ///   "email": "alice.williams@example.com",
    ///   "age": 28
    /// }
    /// Response: 201 Created
    /// {
    ///   "id": 4,
    ///   "name": "Alice Williams",
    ///   "email": "alice.williams@example.com",
    ///   "age": 28
    /// }
    /// </example>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<User>> CreateUser([FromBody] User user)
    {
        // Check model validation (Data Annotations)
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid user data provided");
            return BadRequest(ModelState);
        }

        _logger.LogInformation("Creating new user: {UserName}", user.Name);
        
        var createdUser = await _userService.CreateUserAsync(user);
        
        _logger.LogInformation("User created successfully with ID: {UserId}", createdUser.Id);
        
        // Return 201 Created with Location header
        return CreatedAtAction(
            nameof(GetUserById),
            new { id = createdUser.Id },
            createdUser);
    }

    /// <summary>
    /// Updates an existing user's information.
    /// </summary>
    /// <param name="id">The unique identifier of the user to update</param>
    /// <param name="user">The updated user information</param>
    /// <returns>The updated user</returns>
    /// <response code="200">Returns the updated user</response>
    /// <response code="400">If the user data is invalid or ID mismatch</response>
    /// <response code="404">If the user is not found</response>
    /// <example>
    /// PUT /api/users/1
    /// Request Body:
    /// {
    ///   "id": 1,
    ///   "name": "John Updated",
    ///   "email": "john.updated@example.com",
    ///   "age": 31
    /// }
    /// Response: 200 OK
    /// {
    ///   "id": 1,
    ///   "name": "John Updated",
    ///   "email": "john.updated@example.com",
    ///   "age": 31
    /// }
    /// </example>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] User user)
    {
        // Validate model state
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid user data provided for update");
            return BadRequest(ModelState);
        }

        // Check if ID in route matches ID in body (optional but good practice)
        if (id != user.Id && user.Id != 0)
        {
            _logger.LogWarning("ID mismatch: route ID {RouteId} vs body ID {BodyId}", id, user.Id);
            return BadRequest(new { message = "ID mismatch between route and body" });
        }

        _logger.LogInformation("Updating user with ID: {UserId}", id);
        
        var updatedUser = await _userService.UpdateUserAsync(id, user);
        
        if (updatedUser == null)
        {
            _logger.LogWarning("User with ID {UserId} not found for update", id);
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        _logger.LogInformation("User with ID {UserId} updated successfully", id);
        return Ok(updatedUser);
    }

    /// <summary>
    /// Deletes a user from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the user to delete</param>
    /// <returns>No content on successful deletion</returns>
    /// <response code="200">If the user was successfully deleted</response>
    /// <response code="404">If the user is not found</response>
    /// <example>
    /// DELETE /api/users/1
    /// Response: 200 OK
    /// {
    ///   "message": "User deleted successfully"
    /// }
    /// </example>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteUser(int id)
    {
        _logger.LogInformation("Attempting to delete user with ID: {UserId}", id);
        
        var result = await _userService.DeleteUserAsync(id);
        
        if (!result)
        {
            _logger.LogWarning("User with ID {UserId} not found for deletion", id);
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        _logger.LogInformation("User with ID {UserId} deleted successfully", id);
        return Ok(new { message = "User deleted successfully" });
    }
}

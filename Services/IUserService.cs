using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// Interface defining the contract for user management operations.
/// This interface promotes loose coupling and enables dependency injection.
/// GitHub Copilot helped generate this interface structure and method signatures.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves all users from the data store.
    /// </summary>
    /// <returns>A collection of all users</returns>
    Task<IEnumerable<User>> GetAllUsersAsync();

    /// <summary>
    /// Retrieves a specific user by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user</param>
    /// <returns>The user if found, otherwise null</returns>
    Task<User?> GetUserByIdAsync(int id);

    /// <summary>
    /// Creates a new user in the data store.
    /// </summary>
    /// <param name="user">The user object to create</param>
    /// <returns>The created user with generated Id</returns>
    Task<User> CreateUserAsync(User user);

    /// <summary>
    /// Updates an existing user's information.
    /// </summary>
    /// <param name="id">The unique identifier of the user to update</param>
    /// <param name="user">The updated user information</param>
    /// <returns>The updated user if successful, otherwise null</returns>
    Task<User?> UpdateUserAsync(int id, User user);

    /// <summary>
    /// Deletes a user from the data store.
    /// </summary>
    /// <param name="id">The unique identifier of the user to delete</param>
    /// <returns>True if deletion was successful, otherwise false</returns>
    Task<bool> DeleteUserAsync(int id);

    /// <summary>
    /// Checks if a user exists in the data store.
    /// </summary>
    /// <param name="id">The unique identifier of the user</param>
    /// <returns>True if user exists, otherwise false</returns>
    Task<bool> UserExistsAsync(int id);
}

using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// Implementation of IUserService for managing user operations.
/// Uses an in-memory List for data storage (suitable for development/demo purposes).
/// GitHub Copilot assisted in generating CRUD methods and async implementations.
/// </summary>
public class UserService : IUserService
{
    // In-memory storage for users (thread-safe)
    private readonly List<User> _users;
    private readonly object _lock = new object();
    private int _nextId = 1;

    /// <summary>
    /// Initializes a new instance of UserService with sample data.
    /// </summary>
    public UserService()
    {
        // Initialize with sample users for demonstration
        _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com", Age = 30 },
            new User { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Age = 25 },
            new User { Id = 3, Name = "Bob Johnson", Email = "bob.johnson@example.com", Age = 35 }
        };
        _nextId = 4;
    }

    /// <summary>
    /// Retrieves all users asynchronously.
    /// </summary>
    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        lock (_lock)
        {
            // Return a copy to prevent external modification
            return Task.FromResult<IEnumerable<User>>(_users.ToList());
        }
    }

    /// <summary>
    /// Retrieves a specific user by ID asynchronously.
    /// </summary>
    public Task<User?> GetUserByIdAsync(int id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }
    }

    /// <summary>
    /// Creates a new user asynchronously.
    /// Assigns a unique ID to the user automatically.
    /// GitHub Copilot suggested thread-safe ID generation pattern.
    /// </summary>
    public Task<User> CreateUserAsync(User user)
    {
        lock (_lock)
        {
            // Assign a new unique ID
            user.Id = _nextId++;
            _users.Add(user);
            return Task.FromResult(user);
        }
    }

    /// <summary>
    /// Updates an existing user asynchronously.
    /// Returns null if user doesn't exist.
    /// </summary>
    public Task<User?> UpdateUserAsync(int id, User user)
    {
        lock (_lock)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null)
            {
                return Task.FromResult<User?>(null);
            }

            // Update user properties
            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Age = user.Age;

            return Task.FromResult<User?>(existingUser);
        }
    }

    /// <summary>
    /// Deletes a user asynchronously.
    /// Returns true if deletion was successful, false if user wasn't found.
    /// </summary>
    public Task<bool> DeleteUserAsync(int id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return Task.FromResult(false);
            }

            _users.Remove(user);
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Checks if a user exists in the system.
    /// </summary>
    public Task<bool> UserExistsAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_users.Any(u => u.Id == id));
        }
    }
}

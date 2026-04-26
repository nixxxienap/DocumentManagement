using BCrypt.Net;
using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using DocumentManagement.Features.Services.Interfaces;

namespace DocumentManagement.Features.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _userRepository.GetByUsernameAsync(username);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _userRepository.GetByEmailAsync(email);
    }

    public async Task<User> CreateUserAsync(User user, string password)
    {
        if (await _userRepository.UsernameExistsAsync(user.Username))
        {
            throw new InvalidOperationException($"Username '{user.Username}' already exists.");
        }

        if (await _userRepository.EmailExistsAsync(user.Email))
        {
            throw new InvalidOperationException($"Email '{user.Email}' already exists.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        return await _userRepository.CreateAsync(user);
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        if (await _userRepository.UsernameExistsAsync(user.Username, user.Id))
        {
            throw new InvalidOperationException($"Username '{user.Username}' already exists.");
        }

        if (await _userRepository.EmailExistsAsync(user.Email, user.Id))
        {
            throw new InvalidOperationException($"Email '{user.Email}' already exists.");
        }

        return await _userRepository.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }

    public async Task<bool> ValidateUserAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null || !user.IsActive)
        {
            return false;
        }

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    }

    public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
    {
        return await _userRepository.UsernameExistsAsync(username, excludeId);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        return await _userRepository.EmailExistsAsync(email, excludeId);
    }
}

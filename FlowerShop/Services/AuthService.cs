using FlowerShop.Models;
using FlowerShop.Repositories;
using Microsoft.AspNetCore.Identity;

namespace FlowerShop.Services;

public class AuthService(IUserRepository userRepository)
{
    private readonly PasswordHasher<User> _hasher = new();

    public async Task<User?> ValidateAsync(string username, string password)
    {
        var user = await userRepository.GetByUsernameAsync(username);
        if (user == null)
            return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
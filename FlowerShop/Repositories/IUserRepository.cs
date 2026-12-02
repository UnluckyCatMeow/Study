using FlowerShop.Models;

namespace FlowerShop.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}
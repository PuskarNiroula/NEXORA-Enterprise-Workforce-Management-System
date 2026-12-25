using NEXORA.Application.Dto.User;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface IUserRepository
{
    public Task<User> GetUserByEmailAsync(string email);
    
    public Task<User> CreateUser(User user);
    
    public Task<User?> GetUserByIdAsync(Guid id);
    public Task<List<User>> GetAllUsersAsync();
    public Task<List<Role>> GetMyRolesAsync(Guid userId);
    
    public Task RemoveAllRolesAsync(Guid userId);
    public Task AddRoleAsync(AddRoleDto dto);
    
}
using NEXORA.Application.Dto.Role;
using NEXORA.Application.Dto.User;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IUserService
{
    public Task<List<UserDto>> GetAllUsers();
    public Task<List<RoleDto>> GetMyRoles(string userId);

    public Task AssignRole(AssignRoleDto dto );

}
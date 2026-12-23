using NEXORA.Application.Dto.Role;
using NEXORA.Application.Dto.User;
using NEXORA.Application.Interfaces;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace NEXORA.Application.Services;

public class UserService(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork
    ):IUserService
{
    public async Task<List<UserDto>> GetAllUsers()
    {
        var users = await userRepository.GetAllUsersAsync();
        return users.Select(u => new UserDto()
        {
            Name = u.FullName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            Id = u.Id.ToString()

        }).ToList();

    }
    

    public async Task<List<RoleDto>> GetMyRoles(string userId)
    {
     var roles= await userRepository.GetMyRolesAsync(Guid.Parse(userId));
     return roles.Select(r => new RoleDto
     {
         Name = r.Name,
         Id = r.Id.ToString(),
         Description = r.Description,
         NormalizedName = r.NormalizedName,
         IsDefault = r.IsDefault,
         IsActive = r.IsActive
     }).ToList();

    }

    public async Task AssignRole(AssignRoleDto dto)
    {
       await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await userRepository.RemoveAllRolesAsync(Guid.Parse(dto.UserId));
            foreach (var roleId in dto.RoleIds)
            {
                var addRoleDto = new AddRoleDto(dto.UserId, roleId);
                await userRepository.AddRoleAsync(addRoleDto);
            }

        });

    }
    
    private async Task ValidateUser(string userId)
    {
       var user=await userRepository.GetUserByIdAsync(Guid.Parse(userId));
       if (user == null) throw new System.Exception("User not found");
       
    }

    private async Task ValidateRole(string roleId)
    {
        var role = await roleRepository.GetRoleByIdAsync(roleId);
        if (role == null) throw new System.Exception("Role not found");
    }
}
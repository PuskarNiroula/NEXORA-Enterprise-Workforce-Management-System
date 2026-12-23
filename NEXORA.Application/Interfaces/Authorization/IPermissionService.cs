namespace NEXORA.Application.Interfaces.Authorization;

public interface IPermissionService
{
    Task<bool> UserHasPermissionAsync(
        Guid userId,
        string permission
    );
}
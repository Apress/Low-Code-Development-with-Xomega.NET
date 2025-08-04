using System.Security.Principal;

namespace AdventureWorks.Services.Common;

public static class AppPermissionRules
{
    public static bool HasPermission(this IPrincipal p, AppPermissions permission)
    {
        return permission switch
        {
            AppPermissions.Employee_View => p.IsEmployee(),
            AppPermissions.Employee_View_Others_Pay => p.IsHR(),
            AppPermissions.Employee_View_Others_Private => p.IsHR(),
            AppPermissions.Employee_View_Others => p.IsExecutive() || p.IsHR(),
            AppPermissions.Employee_Create => p.IsHR(true),
            AppPermissions.Employee_Update => p.IsHR(),
            _ => false,
        };
    }
}
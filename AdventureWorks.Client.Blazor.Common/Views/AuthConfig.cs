using AdventureWorks.Services.Common;
using Microsoft.AspNetCore.Authorization;

namespace AdventureWorks.Client.Blazor.Common.Views
{
    public static class AuthConfig
    {
        public static void AddAppPolicies(this AuthorizationOptions opts)
        {
            foreach (var p in Enum.GetValues<AppPermissions>())
            {
                opts.AddPolicy(p.ToString(), policy => policy.RequireAssertion(ctx =>
                    ctx.User.HasPermission(p)));
            }
        }
    }
}

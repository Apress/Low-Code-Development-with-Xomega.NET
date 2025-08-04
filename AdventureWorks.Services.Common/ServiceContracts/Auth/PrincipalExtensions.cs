using AdventureWorks.Services.Common.Enumerations;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;

namespace AdventureWorks.Services.Common;

public static class PrincipalExtensions
{
    public static bool IsEmployee(this IPrincipal principal) =>
        principal.IsInRole(PersonType.Employee) ||
        principal.IsInRole(PersonType.SalesPerson);

    public static bool IsExecutive(this IPrincipal principal)
    {
        if (principal.Identity is ClaimsIdentity ci)
        {
            var orgLvlClaim = ci.Claims.FirstOrDefault(
                c => c.Type == UserInfoPrincipalConverter.ClaimTypeOrgLevel);
            return principal.IsEmployee() && 
                (orgLvlClaim == null || short.Parse(orgLvlClaim.Value) < 2);
        }
        return false;
    }

    public static bool IsHR(this IPrincipal principal, bool manager = false)
    {
        var hrTitle = "Human Resources" + (manager ? " Manager" : "");
        if (principal.Identity is ClaimsIdentity ci)
            return ci.HasClaim(c => 
                c.Type == UserInfoPrincipalConverter.ClaimTypeJobTitle &&
                c.Value.StartsWith(hrTitle));
        return false;
    }

    public static int? GetPersonId(this IPrincipal principal)
    {
        Claim idClaim = null;
        if (principal.Identity is ClaimsIdentity ci &&
            (idClaim = ci.Claims.FirstOrDefault(
                c => c.Type == ClaimTypes.NameIdentifier)) != null)
            return int.Parse(idClaim.Value);
        return null;
    }
}

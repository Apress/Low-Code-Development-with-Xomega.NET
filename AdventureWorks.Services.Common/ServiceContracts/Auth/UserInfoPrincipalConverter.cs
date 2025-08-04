using System.Collections.Generic;
using System.Security.Claims;
using Xomega.Framework.Client;

namespace AdventureWorks.Services.Common
{
    /// <summary>
    /// Converts UserInfo structure to and from a ClaimsPrincipal.
    /// </summary>
    public class UserInfoPrincipalConverter : IPrincipalConverter<UserInfo>
    {
        public const string ClaimTypeJobTitle = "http://adventure-works.com/jobTitle";
        public const string ClaimTypeOrgLevel = "http://adventure-works.com/orgLevel";

        public UserInfo FromPrincipal(ClaimsPrincipal principal)
        {
            var username = principal.FindFirst(ClaimTypes.Email)?.Value;

            if (username != null)
            {
                var userInfo = new UserInfo
                {
                    AuthenticationType = principal.Identity.AuthenticationType,
                    UserName = username,
                    FirstName = principal.FindFirst(ClaimTypes.GivenName)?.Value,
                    LastName = principal.FindFirst(ClaimTypes.Surname)?.Value,
                    PersonType = principal.FindFirst(ClaimTypes.Role)?.Value,
                    JobTitle = principal.FindFirst(ClaimTypeJobTitle)?.Value,
                };
                if (int.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id))
                    userInfo.BusinessEntityId = id;
                if (short.TryParse(principal.FindFirst(ClaimTypeOrgLevel)?.Value, out short lvl))
                    userInfo.OrgLevel = lvl;
                return userInfo;
            }
            return null;
        }

        public ClaimsPrincipal ToPrincipal(UserInfo userInfo)
        {
            var claims = new List<Claim>([
                new Claim(ClaimTypes.NameIdentifier, userInfo.BusinessEntityId.ToString(), ClaimValueTypes.Integer),
                new Claim(ClaimTypes.Name, $"{userInfo.FirstName} {userInfo.LastName}"),
                new Claim(ClaimTypes.GivenName, userInfo.FirstName),
                new Claim(ClaimTypes.Surname, userInfo.LastName),
                new Claim(ClaimTypes.Email, userInfo.UserName),
                new Claim(ClaimTypes.Role, userInfo.PersonType),
            ]);

            if (userInfo.JobTitle != null)
                claims.Add(new Claim(ClaimTypeJobTitle, userInfo.JobTitle));
            if (userInfo.OrgLevel != null)
                claims.Add(new Claim(ClaimTypeOrgLevel, userInfo.OrgLevel.ToString(), ClaimValueTypes.Integer));

            return new ClaimsPrincipal(new ClaimsIdentity(claims, userInfo.AuthenticationType));
        }
    }
}

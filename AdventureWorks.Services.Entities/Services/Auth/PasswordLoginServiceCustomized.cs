using AdventureWorks.Services.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xomega.Framework.Services;

namespace AdventureWorks.Services.Entities
{
    public class PasswordLoginServiceCustomized : PasswordLoginService
    {
        public PasswordLoginServiceCustomized(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }
        public override async Task<Output<UserInfo>> LoginAsync(PasswordCredentials _credentials, CancellationToken token = default)
        {
            if (_credentials == null)
                currentErrors.AddValidationError(Xomega.Framework.Messages.Validation_Required, nameof(_credentials));
            else
            {
                if (string.IsNullOrEmpty(_credentials?.UserName))
                    currentErrors.AddValidationError(Xomega.Framework.Messages.Validation_Required, nameof(_credentials.UserName));
                if (string.IsNullOrEmpty(_credentials?.Password))
                    currentErrors.AddValidationError(Xomega.Framework.Messages.Validation_Required, nameof(_credentials.Password));
            }

            // lookup password
            var pwdQry = from em in ctx.EmailAddress
                         join pw in ctx.Password on em.BusinessEntityId equals pw.BusinessEntityId
                         where em.EmailAddress1 == _credentials.UserName
                         select pw;
            var pwd = await pwdQry.FirstOrDefaultAsync(token);

            // validate password
            // TODO: hash _credentials.Password using pwd.PasswordSalt,
            //       and compare it with pwd.PasswordHash instead
            bool passwordValid = pwd != null && _credentials.Password == "password";
            if (!passwordValid)
                currentErrors.AddValidationError(Messages.InvalidCredentials);

            currentErrors.AbortIfHasErrors();

            var usrQry = from p in ctx.Person
                         join e in ctx.Employee on p.BusinessEntityId equals e.BusinessEntityId into eg
                         from emp in eg.DefaultIfEmpty() // left join to include non-employees
                         where p.BusinessEntityId == pwd.BusinessEntityId
                         select new UserInfo
                         {
                             UserName = _credentials.UserName,
                             FirstName = p.FirstName,
                             LastName = p.LastName,
                             BusinessEntityId = p.BusinessEntityId,
                             PersonType = p.PersonType,
                             JobTitle = emp.JobTitle,
                             OrgLevel = emp.OrganizationLevel
                         };
            var userInfo = await usrQry.FirstOrDefaultAsync(token);
            return await Task.FromResult(new Output<UserInfo>(currentErrors, userInfo));
        }
    }
}
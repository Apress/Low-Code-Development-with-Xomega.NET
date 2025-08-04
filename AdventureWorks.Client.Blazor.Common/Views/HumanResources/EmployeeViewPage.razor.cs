using AdventureWorks.Client.Common.DataObjects;
using AdventureWorks.Services.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using Xomega.Framework.Services;
using Xomega.Framework.Views;

namespace AdventureWorks.Client.Blazor.Common.Views;

public partial class EmployeeViewPage
{
    [Inject] IServiceProvider ServiceProvider { get; set; }

    partial void SetAuthPolicy()
    {
        var qry = QueryHelpers.ParseQuery(Navigation.ToAbsoluteUri(Navigation.Uri).Query);

        if (qry.TryGetValue(ViewParams.Action.Param, out var action)
            && action == ViewParams.Action.Create)
            AuthPolicy = Enum.GetName(AppPermissions.Employee_Create);

        if (qry.TryGetValue(EmployeeObject.BusinessEntityId, out var id))
        {
            var usr = ServiceProvider.GetCurrentPrincipal();
            var empId = usr.GetPersonId()?.ToString();
            AuthPolicy = id == empId ? Enum.GetName(AppPermissions.Employee_View) : 
                Enum.GetName(AppPermissions.Employee_View_Others);
        }
    }
}
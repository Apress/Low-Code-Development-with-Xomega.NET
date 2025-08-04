using AdventureWorks.Services.Common;
using System;
using Xomega.Framework;

namespace AdventureWorks.Client.Common.DataObjects
{
    public class EmployeeListCustomized : EmployeeList
    {
        public EmployeeListCustomized()
        {
        }

        public EmployeeListCustomized(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            if (!CurrentPrincipal.HasPermission(AppPermissions.Employee_Create))
            {
                NewAction.AccessLevel = AccessLevel.None;
            }
        }
    }
}
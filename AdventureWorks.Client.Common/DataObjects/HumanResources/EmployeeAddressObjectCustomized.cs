using AdventureWorks.Services.Common;
using System;
using System.Linq.Expressions;
using Xomega.Framework;

namespace AdventureWorks.Client.Common.DataObjects
{
    public class EmployeeAddressObjectCustomized : EmployeeAddressObject
    {
        public EmployeeAddressObjectCustomized()
        {
        }

        public EmployeeAddressObjectCustomized(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        // perform post initialization
        protected override void OnInitialized()
        {
            base.OnInitialized();

            //if (!CurrentPrincipal.HasPermission(AppPermissions.Employee_Create) &&
            //    !CurrentPrincipal.HasPermission(AppPermissions.Employee_Update))
            //{
            //    CreateAddressAction.AccessLevel = AccessLevel.None;
            //    EditAddressAction.AccessLevel = AccessLevel.None;
            //    LookupAddressAction.AccessLevel = AccessLevel.None;
            //}

            Expression<Func<DataProperty, bool>> expEditAddr = addrId => !addrId.IsNull(null);
            EditAddressAction.SetComputedEnabled(expEditAddr, AddressIdProperty);

            AddressIdProperty.Validator = (dp, val, row) => {
                if (AddressIdProperty.IsNull())
                    AddressIdProperty.AddValidationError(row,
                        Messages.EmployeeView_Error_AddressRequired);
            };
        }
    }
}
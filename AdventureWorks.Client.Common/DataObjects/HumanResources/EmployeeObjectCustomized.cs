using AdventureWorks.Services.Common;
using AdventureWorks.Services.Common.Enumerations;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Xomega.Framework;
using Xomega.Framework.Lookup;
using Xomega.Framework.Properties;
using static AdventureWorks.Services.Common.Enumerations.PayFrequency;

namespace AdventureWorks.Client.Common.DataObjects
{
    public class EmployeeObjectCustomized : EmployeeObject
    {
        public EmployeeObjectCustomized()
        {
        }

        public EmployeeObjectCustomized(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            if (!CurrentPrincipal.HasPermission(AppPermissions.Employee_Create) &&
                !CurrentPrincipal.HasPermission(AppPermissions.Employee_Update))
            {
                AccessLevel = AccessLevel.ReadOnly;
                //SaveAction.AccessLevel = AccessLevel.None;
                AddressObject.CreateAddressAction.AccessLevel = AccessLevel.None;
                AddressObject.EditAddressAction.AccessLevel = AccessLevel.None;
                AddressObject.LookupAddressAction.AccessLevel = AccessLevel.None;
            }

            BusinessEntityIdProperty.Change += (sender, e) => {
                if (!e.Change.IncludesValue()) return;
                bool self = BusinessEntityIdProperty.Value?.Id ==
                            CurrentPrincipal.GetPersonId()?.ToString();
                AccessLevel alPay = self || CurrentPrincipal.HasPermission(
                    AppPermissions.Employee_View_Others_Pay) ?
                    AccessLevel.Full : AccessLevel.None;
                AccessLevel alPrivate = self || CurrentPrincipal.HasPermission(
                    AppPermissions.Employee_View_Others_Private) ?
                    AccessLevel.Full : AccessLevel.None;

                SalariedFlagProperty.AccessLevel = alPay;
                PayRateProperty.AccessLevel = alPay;
                PayFrequencyProperty.AccessLevel = alPay;
                AnnualPayProperty.AccessLevel = alPay;
                VacationHoursProperty.AccessLevel = alPay;
                SickLeaveHoursProperty.AccessLevel = alPay;
                BirthDateProperty.AccessLevel = alPrivate;
                NationalIdNumberProperty.AccessLevel = alPrivate;
                LoginIdProperty.AccessLevel = alPrivate;
                MaritalStatusProperty.AccessLevel = alPrivate;
            };

            // set PhoneNumberTypeId as required if PhoneNumber is not null
            Expression<Func<TextProperty, bool>> expPhNumType = phNum => !phNum.IsNull(null);
            PhoneNumberTypeIdProperty.SetComputedRequired(expPhNumType, PhoneNumberProperty);

            PayRateProperty.MinimumValue = 6.5M;
            PayRateProperty.MinimumAllowed = true;
            PayRateProperty.MaximumValue = 200;
            PayRateProperty.MaximumAllowed = true;

            Expression<Func<EmployeeObject, object>> expAnnualPay = 
                obj => ComputeAnnualPay(obj.PayRateProperty.Value, obj.PayFrequencyProperty.Value);
            AnnualPayProperty.SetComputedValue(expAnnualPay, this);

            Expression<Func<EnumByteProperty, object>> expShiftStart =
                shift => shift.Value == null ? null : shift.Value[Shift.Attributes.StartTime];
            ShiftStartProperty.SetComputedValue(expShiftStart, ShiftIdProperty);

            Expression<Func<EnumByteProperty, object>> expShiftEnd =
                shift => shift.Value == null ? null : shift.Value[Shift.Attributes.EndTime];
            ShiftEndProperty.SetComputedValue(expShiftEnd, ShiftIdProperty);

            Expression<Func<EnumIntProperty, object>> expOrgLevel = mgr => GetOrgLevel(mgr.Value);
            OrganizationLevelProperty.SetComputedValue(expOrgLevel, ManagerIdProperty);

            ManagerIdProperty.KeyFormat = Header.FieldText;
        }

        private static object GetOrgLevel(Header mgr)
        {
            if (mgr == null) return null;
            var mgrLvlAttr = mgr[Employee.Attributes.OrganizationLevel];
            if (mgrLvlAttr == null) return 1;
            if (int.TryParse(mgrLvlAttr.ToString(), out int mgrLvl))
                return mgrLvl + 1;
            return null; // bad data
        }

        private static decimal? ComputeAnnualPay(decimal? payRate, Header payFrequency)
        {
            if (payRate == null) return null;
            return (payFrequency?.Id) switch
            {
                Biweekly => payRate * 26,
                Monthly => payRate * 12,
                _ => null,
            };
        }

        public override async Task<ErrorList> SaveAsync(object options, CancellationToken token = default)
        {
            var errLst = await base.SaveAsync(options, token);
            if (!errLst.HasErrors())
            {
                LookupCache.Get(ServiceProvider, LookupCache.Global).RemoveLookupTable(Employee.EnumName);
            }
            return errLst;
        }
    }
}
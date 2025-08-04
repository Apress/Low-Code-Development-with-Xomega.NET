using AdventureWorks.Services.Common;
using System;

namespace AdventureWorks.Client.Common.ViewModels
{
    public class EmployeeViewModelCustomized : EmployeeViewModel
    {
        public EmployeeViewModelCustomized(IServiceProvider sp) : base(sp)
        {
        }

        public override string BaseTitle => base.BaseTitle + (MainObj.IsNew ? "" :
            $" - {MainObj.LastNameProperty.Value}, {MainObj.FirstNameProperty.Value}");

        private bool IsSelf() =>
            MainObj.BusinessEntityIdProperty.Value?.Id ==
            MainObj.CurrentPrincipal.GetPersonId()?.ToString();

        public override bool PanelPay_Visible => IsSelf() ||
            MainObj.CurrentPrincipal.HasPermission(AppPermissions.Employee_View_Others_Pay);

        public override bool PanelBenefits_Visible => PanelPay_Visible;

        public override bool PanelPayHistory_Visible => PanelPay_Visible;

        public override bool PanelReports_Visible => !MainObj.IsNew;

        public override bool PanelHistory_Visible => !MainObj.IsNew;
    }
}
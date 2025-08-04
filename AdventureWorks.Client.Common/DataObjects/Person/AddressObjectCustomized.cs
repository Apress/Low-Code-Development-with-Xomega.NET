using AdventureWorks.Services.Common.Enumerations;
using System;

namespace AdventureWorks.Client.Common.DataObjects
{
    public class AddressObjectCustomized : AddressObject
    {
        public AddressObjectCustomized()
        {
        }

        public AddressObjectCustomized(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            // filter state selection list to the selected country
            StateProvinceIdProperty.SetCascadingProperty(
                StateProvince.Attributes.CountryRegionCode, CountryProperty);

            // auto-populate country, if blank, based on state selection
            StateProvinceIdProperty.AsyncChange += async (sender, e, token) =>
            {
                if (e.Change.IncludesValue() &&
                    StateProvinceIdProperty.Editing && 
                    CountryProperty.IsNull())
                {
                    await CountryProperty.SetValueAsync(
                        StateProvinceIdProperty.Value[StateProvince.Attributes.CountryRegionCode],
                        e.Row, token);
                }
            };
        }
    }
}
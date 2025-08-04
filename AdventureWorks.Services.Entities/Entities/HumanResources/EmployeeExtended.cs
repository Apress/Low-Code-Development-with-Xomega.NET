namespace AdventureWorks.Services.Entities
{
    public partial class Employee
    {
        // add custom methods and properties here
        public virtual SalesPerson SalesPersonObject { get; set; }
    }
}
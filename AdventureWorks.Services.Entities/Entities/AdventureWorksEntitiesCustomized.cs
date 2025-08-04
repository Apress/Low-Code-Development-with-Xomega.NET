using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Services.Entities;

public class AdventureWorksEntitiesCustomized
    (DbContextOptions<AdventureWorksEntitiesCustomized> options)
    : AdventureWorksEntities(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SalesPerson>()
            .HasOne(e => e.BusinessEntityObject)
            .WithOne(e => e.SalesPersonObject)
            .HasForeignKey<SalesPerson>(e => e.BusinessEntityId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

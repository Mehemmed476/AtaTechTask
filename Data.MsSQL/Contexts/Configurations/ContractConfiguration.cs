using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.MsSQL.Contexts.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("Contracts");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.ContDate)
            .IsRequired()
            .HasColumnType("datetime");

        builder.Property(e => e.Salary)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        builder.HasOne(c => c.Employee)
            .WithMany(e => e.Contracts)
            .HasForeignKey(e => e.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(c => c.Position)
            .WithMany(e => e.Contracts)
            .HasForeignKey(e => e.PositionId)
            .OnDelete(DeleteBehavior.Restrict);
            
    }
}
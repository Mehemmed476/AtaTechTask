using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.MsSQL.Contexts.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("Positions");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.PositionName)
            .IsRequired()
            .HasMaxLength(50);
    }
}
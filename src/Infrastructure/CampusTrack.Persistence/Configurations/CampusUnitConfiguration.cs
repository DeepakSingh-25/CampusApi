using CampusTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusTrack.Persistence.Configurations;

public class CampusUnitConfiguration : IEntityTypeConfiguration<CampusUnit>
{
    public void Configure(EntityTypeBuilder<CampusUnit> b)
    {
        b.ToTable("tb_campus_units");
        b.HasKey(x => x.Id);
        b.Property(x => x.Kind).HasMaxLength(12);
        b.Property(x => x.Name).HasMaxLength(120);
        b.Property(x => x.UniqueKey).HasMaxLength(120);
        b.Property(x => x.Code).HasMaxLength(32);
        b.Property(x => x.Location).HasMaxLength(200);
        b.Property(x => x.Head).HasMaxLength(120);
        b.Property(x => x.StaffCategory).HasMaxLength(80);
        b.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<CampusUnit>().WithMany().HasForeignKey(x => new { x.CompanyId, x.ParentId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.UniqueKey }).IsUnique()
            .HasFilter("[ParentId] IS NULL AND [IsDeleted] = 0");
        b.HasIndex(x => new { x.CompanyId, x.ParentId, x.UniqueKey }).IsUnique()
            .HasFilter("[ParentId] IS NOT NULL AND [IsDeleted] = 0");
    }
}

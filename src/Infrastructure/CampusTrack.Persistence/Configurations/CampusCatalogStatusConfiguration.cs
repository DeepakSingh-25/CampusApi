using CampusTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusTrack.Persistence.Configurations;

public class CampusCatalogStatusConfiguration : IEntityTypeConfiguration<CampusCatalogStatus>
{
    public void Configure(EntityTypeBuilder<CampusCatalogStatus> b)
    {
        b.ToTable("tb_campus_catalog_status");
        b.Property(x => x.EntryKey).HasMaxLength(80);
        b.HasIndex(x => new { x.CompanyId, x.EntryKey }).IsUnique();
        b.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

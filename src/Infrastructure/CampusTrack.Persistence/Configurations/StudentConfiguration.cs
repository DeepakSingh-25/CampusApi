using CampusTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusTrack.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.ToTable("tb_students");
        b.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(s => new { s.CompanyId, s.AdmissionNumber }).IsUnique();
        b.Property(s => s.AdmissionNumber).HasMaxLength(50);
        b.Property(s => s.Name).HasMaxLength(150);
        b.Property(s => s.Programme).HasMaxLength(120);
        b.Property(s => s.Section).HasMaxLength(32);
        b.Property(s => s.Blood).HasMaxLength(8);
        b.Property(s => s.Residence).HasMaxLength(120);
        b.Property(s => s.Mentor).HasMaxLength(150);
        b.Property(s => s.Fees).HasMaxLength(16);
        b.Property(s => s.Status).HasMaxLength(24);
        b.Property(s => s.Revision).IsConcurrencyToken();
    }
}

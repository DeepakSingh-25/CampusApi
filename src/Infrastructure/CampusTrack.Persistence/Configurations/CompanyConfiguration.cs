using CampusTrack.Domain.Constants;
using CampusTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusTrack.Persistence.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("tb_companies");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LegalName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Gstin).HasMaxLength(15).IsRequired();
            builder.Property(x => x.Pan).HasMaxLength(10).IsRequired();
            builder.Property(x => x.RegistrationType).HasMaxLength(20).IsRequired();
            builder.Property(x => x.State).HasMaxLength(50).IsRequired();
            builder.Property(x => x.StateCode).HasMaxLength(2).IsRequired();

            // GSTIN unique — sirf active (non-deleted) rows par
            builder.HasIndex(x => x.Gstin)
                .IsUnique()
                .HasDatabaseName(DbIndexes.CompanyGstin)
                .HasFilter("[IsDeleted] = 0");

            // Optional columns
            builder.Property(x => x.TradeName).HasMaxLength(100);
            builder.Property(x => x.BusinessSize).HasMaxLength(20);
            builder.Property(x => x.Industry).HasMaxLength(100);
            builder.Property(x => x.AddressLine1).HasMaxLength(200);
            builder.Property(x => x.AddressLine2).HasMaxLength(200);
            builder.Property(x => x.City).HasMaxLength(100);
            builder.Property(x => x.Pincode).HasMaxLength(6);
            builder.Property(x => x.Email).HasMaxLength(256);
            builder.Property(x => x.Phone).HasMaxLength(40);
            builder.Property(x => x.RegisteredAddress).HasMaxLength(500);
            builder.Property(x => x.FinancialYearStart).HasMaxLength(9).HasDefaultValue("April");
            builder.Property(x => x.DefaultCurrency).HasMaxLength(3).HasDefaultValue("INR");
            builder.Property(x => x.WorkingDayStart).HasMaxLength(5).HasDefaultValue("09:00");
            builder.Property(x => x.WorkingDayEnd).HasMaxLength(5).HasDefaultValue("15:45");
            builder.Property(x => x.GraceMinutes).HasDefaultValue(10);
            builder.Property(x => x.DirectoryView).HasMaxLength(4).HasDefaultValue("Grid");
            builder.Property(x => x.StudentIdPrefix).HasMaxLength(16).HasDefaultValue("STU");
            builder.Property(x => x.FacultyIdPrefix).HasMaxLength(16).HasDefaultValue("FAC");
            builder.Property(x => x.EmployeeIdPrefix).HasMaxLength(16).HasDefaultValue("EMP");
            builder.Property(x => x.Website).HasMaxLength(200);
            builder.Property(x => x.BankName).HasMaxLength(100);
            builder.Property(x => x.AccountNo).HasMaxLength(20);
            builder.Property(x => x.Ifsc).HasMaxLength(11);
            builder.Property(x => x.Branch).HasMaxLength(100);
            builder.Property(x => x.TermsAndConditions).HasMaxLength(2000);
        }
    }
}

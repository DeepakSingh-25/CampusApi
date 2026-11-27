using CampusTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusTrack.Persistence.Configurations;

public class StudentAttendanceConfiguration : IEntityTypeConfiguration<AttendanceCode>,
    IEntityTypeConfiguration<AttendanceMonth>, IEntityTypeConfiguration<AttendanceMark>
{
    public void Configure(EntityTypeBuilder<AttendanceCode> b)
    {
        b.ToTable("tb_attendance_codes");
        b.Property(x => x.Code).HasMaxLength(12);
        b.Property(x => x.Meaning).HasMaxLength(100);
        b.Property(x => x.Category).HasMaxLength(16);
        b.Property(x => x.Credit).HasPrecision(3,2);
        b.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new {x.CompanyId,x.Code}).IsUnique().HasFilter(null);
        (string Code,string Meaning,decimal Credit,string Category)[] standard = [
            ("PR","Present",1,"Working"),("AB","Absent",0,"Absence"),("LV","Leave",0,"Leave"),
            ("SL","Sick leave",0,"Leave"),("CL","Casual leave",0,"Leave"),("ML","Medical leave",0,"Leave"),
            ("HD","Half day",0.5m,"Working"),("LT","Late",1,"Working"),("EE","Early exit",1,"Working"),
            ("SP","Sports",1,"Working"),("FT","Field trip",1,"Working"),("OD","On duty",1,"Working"),
            ("WO","Week off",0,"Non-working"),("PH","Public holiday",0,"Non-working"),
            ("HO","Holiday",0,"Non-working"),("UA","Unauthorised absence",0,"Absence")];
        b.HasData(standard.Select((s,i) => new AttendanceCode {
            Id=Guid.Parse($"e20bc0de-0000-4000-8000-{i+1:D12}"), Code=s.Code, Meaning=s.Meaning, Credit=s.Credit, Category=s.Category
        }));
    }
    public void Configure(EntityTypeBuilder<AttendanceMonth> b)
    {
        b.ToTable("tb_student_attendance_months");
        b.HasKey(x => new {x.CompanyId,x.Month});
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasOne<Company>().WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
    public void Configure(EntityTypeBuilder<AttendanceMark> b)
    {
        b.ToTable("tb_student_attendance_marks");
        b.HasKey(x => new {x.StudentId,x.Day});
        b.HasOne<Student>().WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<AttendanceCode>().WithMany().HasForeignKey(x => x.CodeId).OnDelete(DeleteBehavior.Restrict);
    }
}

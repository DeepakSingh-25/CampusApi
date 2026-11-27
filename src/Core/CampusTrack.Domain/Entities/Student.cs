using CampusTrack.Domain.Common;

namespace CampusTrack.Domain.Entities;

public class Student : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string AdmissionNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public string Programme { get; set; } = "";
    public int Semester { get; set; }
    public string Section { get; set; } = "";
    public DateOnly Admitted { get; set; }
    public string Blood { get; set; } = "";
    public string Residence { get; set; } = "";
    public string Fees { get; set; } = "";
    public string Mentor { get; set; } = "";
    public string Status { get; set; } = "On Roll";
    public Guid Revision { get; set; } = Guid.NewGuid();
}

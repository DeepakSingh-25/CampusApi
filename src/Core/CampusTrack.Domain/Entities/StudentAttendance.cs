namespace CampusTrack.Domain.Entities;

public class AttendanceCode
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Meaning { get; set; } = "";
    public decimal Credit { get; set; }
    public string Category { get; set; } = "";
}

public class AttendanceMonth
{
    public Guid CompanyId { get; set; }
    public DateOnly Month { get; set; }
    public Guid Revision { get; set; }
    public bool Locked { get; set; }
}

public class AttendanceMark
{
    public Guid StudentId { get; set; }
    public DateOnly Day { get; set; }
    public Guid CodeId { get; set; }
    public Guid RecordedBy { get; set; }
    public DateTime RecordedOn { get; set; }
}

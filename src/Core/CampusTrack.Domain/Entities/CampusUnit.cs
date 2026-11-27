using CampusTrack.Domain.Common;

namespace CampusTrack.Domain.Entities;

public class CampusUnit : BaseEntity
{
    public Guid CompanyId { get; set; }
    public Guid? ParentId { get; set; }
    public string Kind { get; set; } = "";
    public string Name { get; set; } = "";
    public string UniqueKey { get; set; } = "";
    public string? Code { get; set; }
    public string? Location { get; set; }
    public string? Head { get; set; }
    public string? StaffCategory { get; set; }
    public bool IsActive { get; set; } = true;
}

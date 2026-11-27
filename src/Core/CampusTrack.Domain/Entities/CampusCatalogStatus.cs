using CampusTrack.Domain.Common;

namespace CampusTrack.Domain.Entities;

public class CampusCatalogStatus : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string EntryKey { get; set; } = "";
    public bool Active { get; set; }
}

using CampusTrack.Domain.Common;

namespace CampusTrack.Domain.Entities
{
    // Business / company jiske under users kaam karte hain
    public class Company : BaseEntity
    {
        public string LegalName { get; set; } = string.Empty;
        public string? TradeName { get; set; }
        public string Gstin { get; set; } = string.Empty;
        public string Pan { get; set; } = string.Empty;
        public string RegistrationType { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string StateCode { get; set; } = string.Empty;
        public string? BusinessSize { get; set; }
        public string? Industry { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? RegisteredAddress { get; set; }
        public string FinancialYearStart { get; set; } = "April";
        public string DefaultCurrency { get; set; } = "INR";
        public string WorkingDayStart { get; set; } = "09:00";
        public string WorkingDayEnd { get; set; } = "15:45";
        public int GraceMinutes { get; set; } = 10;
        public string DirectoryView { get; set; } = "Grid";
        public string StudentIdPrefix { get; set; } = "STU";
        public string FacultyIdPrefix { get; set; } = "FAC";
        public string EmployeeIdPrefix { get; set; } = "EMP";
        public string? Website { get; set; }
        public string? BankName { get; set; }
        public string? AccountNo { get; set; }
        public string? Ifsc { get; set; }
        public string? Branch { get; set; }
        public string? TermsAndConditions { get; set; }
    }
}

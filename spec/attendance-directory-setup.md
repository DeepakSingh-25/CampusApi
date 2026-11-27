# Attendance Setup and User Directory Setup

Both pages use the signed-in user's linked campus. Active members can read, and Owner / Admin can save. Each campus starts with the existing standard catalogs, all active, and the existing form defaults.

1. Attendance Setup manages programme and class/section status, working-day start and end, and grace minutes. Require valid times, end after start and grace within the working day. Student Attendance displays the saved schedule.
2. User Directory Setup reads the same academic entries and links to Attendance for changes. It manages student categories, guardian relations and blood groups. Directory preferences store Grid/List and student, faculty and employee ID prefixes. Existing identifiers remain intact. Directory lists use the saved initial layout.
3. Implement authenticated setup reads, separate preference updates and individual catalog-status updates scoped by company. Preserve standard entry names and use stable keys for status. Store changes in SQL Server, retain drafts on errors and confirm saves only after API success.
4. Test persistence, defaults, validation, module ownership, campus isolation and role permissions. Build Angular and verify the migration on CampusTrack.

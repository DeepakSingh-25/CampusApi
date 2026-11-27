# Attendance Code and Student Attendance

The code catalog supplies the monthly register, legend, daily marks and credit totals. All campuses can read the existing standard codes. An active Owner / Admin can add campus-specific codes with a meaning, category and daily credit. Code definitions are stable once used in a register.

The register lists students admitted by the end of the selected month in the signed-in user's campus. Unmarked dates stay blank. Members can search, filter by programme and export the filtered register. Administrators can mark or correct a day from admission through today and lock a completed month. Calendar boundaries use India time. A month revision detects concurrent changes, including an edit racing with a lock.

The percentage is credited days divided by marked days excluding non-working codes. Absence and leave counts use their respective categories. Today's pending count includes eligible students with no saved mark.

## Implementation plan

1. Add standard and campus code definitions, monthly register revisions and per-student daily marks in SQL Server.
2. Add authenticated catalog and monthly register reads, plus admin-only code creation, mark updates and month locking.
3. Replace both demo screens with API data and retain search, pagination, CSV and Attendance Setup timings.
4. Test credit, persistence, lock behavior, stale edits, date validation and tenant permissions. Build Angular and verify the migration in CampusTrack.

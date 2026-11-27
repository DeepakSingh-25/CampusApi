# Settings · Branches, Departments and Designations

The three settings pages show the signed-in user's campus organization. A department belongs to a branch and a designation belongs to a department. The database starts empty. The application resolves the company from the session on every request.

| Page | Fields | Unique within |
| --- | --- | --- |
| Branches | Name, code, location, active/inactive status | Branch code per campus |
| Departments | Name, code, branch, department head | Department code per branch |
| Designations | Name, staff category, department, active/inactive status | Designation name per department |

Active campus members can list and inspect records. Owners/admins can add and edit. Parent choices use saved IDs, including when names repeat across branches. Renaming a parent updates its displayed name throughout the hierarchy. Existing search, last-column filtering, pagination and detail views remain available.

## Implementation plan

1. Add company-scoped organization records, parent foreign keys and unique indexes. Generate a forward migration.
2. Implement authenticated list, create and update endpoints. Validate field lengths, parent type, company ownership, permissions and duplicate keys.
3. Connect each Angular page to the API. Show empty, loading, saving and retry states and retain drafts on validation errors.
4. Verify hierarchy persistence and access boundaries with endpoint tests, build Angular and apply the migration to CampusTrack.

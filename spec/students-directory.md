# User Directory → Students

An active member can view their campus roster, search, filter, page through records and generate individual or selected ID cards. An Owner / Admin can admit students, edit their name, residence and fee status, and confirm long leave, passing out or TC issuance. New admissions can start On Roll or Provisional. The admission number combines the campus student prefix with an entered suffix and is unique within the campus.

## Implementation plan

1. Store students in a campus-scoped table with an immutable admission number and a revision for detecting concurrent edits.
2. Provide authenticated list, create, edit and status endpoints. Derive campus from the session. Validate active academic and blood-group choices for new admissions. Preserve historical values when setup changes.
3. Connect the existing student views and card selection to the API. Provide an admission form, read-only member access, validation feedback and a distinct empty state.
4. Test reload, duplicates, concurrent edits, status rules and campus isolation. Build Angular and apply and verify the migration on CampusTrack.

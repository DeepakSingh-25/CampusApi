# Settings → Campus Profile

An authenticated user reads their linked company's profile at `GET /api/settings/campus-profile`. An active Owner / Admin can update it with `PUT` on the same route. Both endpoints resolve the company from the signed-in user. A missing company returns 409.

The form edits campus name, legal entity name, contact email, phone, financial year start month, three-letter currency code and registered address. GSTIN and PAN display the values established at registration. For existing companies, the screen initially uses trade name or legal name, the stored contact details and address, April and INR.

Keep the form draft separate from saved identity. Display load, validation, save and retry states. After a successful save, the shell and ID-card views use the saved campus name. Reloading the page reads the server again.

## Implementation plan

1. Extend the company model and generate an idempotent migration for CampusTrack.
2. Implement the query, update command, validation and role checks.
3. Replace local browser profile storage with API reads and writes.
4. Run integration tests for persistence, isolation and permissions, build Angular, and verify the migration on CampusTrack.

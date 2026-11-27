# Dashboard attendance

Attendance Today and Daily Attendance show student marks for the signed-in campus on today's India calendar date. Both widgets link to Student Attendance and use a single summary response.

Attendance Today shows absent students and the percentage of attendance credit across marked days, excluding non-working codes from the denominator. Half days contribute 0.5. With no eligible marks the percentage is unavailable. Daily Attendance counts each saved mark once, groups by attendance code and includes custom codes. Unmarked students contribute to neither the absent count nor the donut.

## Implementation plan

1. Aggregate today's marks by code using the existing student, mark and code tables. Reuse register authorization and its campus clock.
2. Load the summary when the dashboard opens. Render loading, empty, failure and retry states for these two widgets.
3. Verify the date and company boundaries, corrections, partial credit and non-working codes with endpoint tests. Build the Angular dashboard.

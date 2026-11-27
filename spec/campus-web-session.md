# CampusTrack admin session

An active, email-verified campus administrator can sign in with the existing email/mobile and password contract. The server owns identity and role. The header uses the full name, email and role returned by the current-user endpoint. The existing admin fixture has the role `Owner / Admin`.

1. Send credentials and the remember-me choice to `POST /api/auth/login`. Complete email verification when the response requires an OTP.
2. Run an Angular activation guard for the dashboard, account and module routes, including on a direct link or reload. Check `GET /api/auth/me` before activation. On a 401, call `POST /api/auth/refresh` once and retry the current-user request. An expired session returns to sign-in with the requested internal route. Service failures allow retry.
3. Submit `POST /api/auth/logout` with the session cookies. Confirm sign-out after the server acknowledges it.
4. Verify that an admin's identity and role survive refresh and that signing out invalidates the refresh cookie. Build the Angular app to check template bindings.

The account profile reads the same current-user response as the header. It displays the stored email verification status and the last login and password-change timestamps in the browser's local time. Missing timestamps, mobile numbers and company names display as a dash. The account identity fields are read-only.

Local Angular development proxies `/api/**` to the API HTTPS launch profile on port 7100. Production hosting must route `/api` to campusApi on the same HTTPS origin so the browser can use the API's secure HttpOnly cookies.

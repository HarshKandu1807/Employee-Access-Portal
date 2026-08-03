# Security

This project implements several security controls based on the OWASP Top 10 recommendations.

## OWASP Items Addressed

### A01: Broken Access Control
- Protected all employee management endpoints by validating the user session.
- Unauthenticated users are redirected to the login page or receive an HTTP 401 response for AJAX requests.

### A02: Cryptographic Failures
- Passwords are not stored in plain text.
- Passwords are hashed using SHA-256 with a unique salt before being stored in the database.

### A03: Injection
- All database operations use parameterized SQL queries to prevent SQL Injection attacks.

### A03: Cross-Site Scripting (XSS)
- Employee data displayed in the UI is HTML encoded using `escapeHtml()` before rendering.

### A05: Security Misconfiguration
- Server-side validation is implemented for all Create and Update operations.
- Client-side validation improves user experience but is not relied upon for security.

### A09: Security Logging and Monitoring Failures
- Unhandled exceptions are logged using NLog with timestamps, exception messages, and stack traces.

### Additional Protection
- CSRF protection has been implemented for all Create, Update, and Delete operations using a session-based CSRF token that is validated on the server.

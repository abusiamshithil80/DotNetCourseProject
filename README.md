# CertVerify - Member 2 core

This workspace follows the three-tier layout used in the Tier_E reference:

- `Project/` - ASP.NET Core Web API, controllers, and the session authorization guard.
- `Project.BLL/` - DTOs, AutoMapper profile, password/signature helpers, and services.
- `Project.DAL/` - EF Core models, `AppDbContext`, and repositories.

The Member 2 API covers session login/logout/me, Admin user management, and authenticated student management. API responses use DTOs; `UserDto` never contains a password.

## Run in VS Code

1. Open `DotNetProject.code-workspace` or `CertVerify.slnx`.
2. Set `ConnectionStrings:DefaultConnection` to a SQL Server connection available on your machine. The checked-in default follows the assignment's SQL Server LocalDB example.
3. Replace `Hmac:SecretKey` with the team's shared development secret. Keep it the same for certificate creation and verification.
4. From the workspace root, apply the checked-in initial migration:

   ```sh
   dotnet ef database update --project Project.DAL/Project.DAL.csproj --startup-project Project/Project.csproj --context AppDbContext
   ```

5. Run the API project. The seeded Admin is `admin@certverify.com` with password `Admin123`; change this seed before any real deployment.
6. Import `postman/CertVerify.postman_collection.json` and call the login request first. Postman retains the session cookie for protected routes.

The default LocalDB connection is a Windows SQL Server LocalDB setting. On macOS, use a SQL Server instance reachable from the Mac (for example, a local SQL Server container) and provide its connection string through user secrets or an environment variable.

## Member 2 routes

- `POST /api/auth/login`, `POST /api/auth/logout`, `GET /api/auth/me`
- `GET /api/user`, `GET /api/user/{id}`, `POST /api/user`, `DELETE /api/user/{id}` - Admin only
- `GET /api/student`, `GET /api/student/search?q=...`, `GET /api/student/{id}`, `GET /api/student/by-registration/{registrationNumber}`
- `POST /api/student`, `PUT /api/student/{id}` - signed-in Staff or Admin
- `DELETE /api/student/{id}` - Admin only

When an existing student is updated, the service rebuilds the certificate signature through `SignatureHelper`. That helper is the shared integration point and must use the exact same field normalization as Member 1's verification code.

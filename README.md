# User Management API (ASP.NET Core)

A simple, educational REST API for the Coursera *Building a Simple API with Copilot* peer-reviewed project.

## Features
- Create, list, view, update, and delete users (`GET`, `POST`, `PUT`, `DELETE`)
- Data annotation validation for names, email addresses, and ages
- Case-insensitive unique email check; HTTP 409 for duplicates
- HTTP 400 for invalid data, 404 for missing records, 201 for creation, and 204 for deletion
- Dependency injection through `IUserService`
- Custom middleware that logs request method, path, status, and duration
- Problem-details error handling for unexpected errors

## Requirements
- **.NET 10 SDK** installed locally

## Run
```bash
dotnet restore
dotnet build
dotnet run --launch-profile UserManagementAPI
```
Then use `http://localhost:5050/api/users`. A `.http` request collection is included for editors that support it.

## Endpoints
| Method | Path | Purpose |
| --- | --- | --- |
| GET | `/api/users` | List users |
| GET | `/api/users/{id}` | Get user |
| POST | `/api/users` | Create user |
| PUT | `/api/users/{id}` | Update user |
| DELETE | `/api/users/{id}` | Delete user |

## Example JSON for POST / PUT
```json
{"name":"Ayesha Khan","email":"ayesha@example.com","age":22}
```

## Quick manual test
Run the application and execute these commands in a separate terminal:
```bash
curl -i http://localhost:5050/api/users
curl -i -X POST http://localhost:5050/api/users -H 'Content-Type: application/json' -d '{"name":"Ayesha Khan","email":"ayesha@example.com","age":22}'
curl -i http://localhost:5050/api/users/1
curl -i -X PUT http://localhost:5050/api/users/1 -H 'Content-Type: application/json' -d '{"name":"Ayesha K.","email":"ayesha@example.com","age":23}'
curl -i -X DELETE http://localhost:5050/api/users/1
curl -i -X POST http://localhost:5050/api/users -H 'Content-Type: application/json' -d '{"name":"","email":"wrong","age":0}'
```
Also try creating duplicate emails (HTTP 409) and finding a missing ID (HTTP 404). Check console logs for request duration.

## Important scope limits
- **In-memory only:** data is reset when the server restarts. No database is included.
- **No authentication:** logging middleware is implemented to satisfy the middleware requirement. Never deploy this example publicly to manage real personal data without authentication, authorization and persistent storage.
- **Not runtime-tested in the generation environment:** run `dotnet build` and the manual requests yourself before submitting.

## Copilot assistance
See [COPILOT_USAGE.md](COPILOT_USAGE.md) for an accurate description of Copilot drafting and code-review assistance.

## Upload to GitHub
Create a **public** repository, upload the **contents of this folder** while preserving its subfolders, and submit the repository URL to Coursera. Do not submit only a ZIP file if the reviewer expects browsable source code.

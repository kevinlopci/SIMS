## Disclaimer

I take no responsibility for any misuse, damage, or consequences resulting from the use of this program.

Overview
SIMS (Security Incident Management System) is a simple multi-service .NET solution for managing and logging IT security incidents.
It allows users to manually record, update, and escalate incidents while administrators manage users and monitor logs.
The system runs as four Docker containers: API, APP (Console), SQL Server, and Redis.


Architecture


API – ASP.NET Core Web API exposing REST endpoints for authentication, user, and incident management.

APP (Console) – CLI client communicating with the API via HTTP.

SQL Server – stores users and incidents.

Redis – stores logs with Id, Timestamp, LogLevel, and Message.

Container composition (docker-compose.yml):

services:
  api:
    build: ./src/API
    ports: ["8080:8080"]
    depends_on: [sqlserver, redis]

  app:
    build: ./src/APP
    depends_on: [api]

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      SA_PASSWORD: Your_strong_password123!
      ACCEPT_EULA: Y
    ports: ["1433:1433"]

  redis:
    image: redis:7
    ports: ["6379:6379"]




How to Run

Local (Rider / VS)

Start SQL Server and Redis (e.g. with Docker).
Update connection strings in appsettings.Development.json if needed.
Run the API project (dotnet run in src/API).
Run the console app (dotnet run in src/APP`).


Docker

docker compose build
docker compose up -d


The API will be available at http://localhost:8080/swagger
The console app connects to the API automatically through the Docker network.


Features (as required by SIMS)


Manual recording of incidents

Fields: Handler, Reporter, Severity, Status, CVE, System, Description, Timestamp, EscalationLevel.



Escalation

Reassigns an incident to the next admin or increases severity level.



User management with roles

Admin and User roles; only admins can create/disable users.



Logging (Redis)


Each action (login, user changes, incident updates) stored as JSON:

{ "Id": 42, "Timestamp": "2025-10-15T10:23Z", "Level": "INFO", "Message": "Incident 12 escalated" }






Functions implemented

User add / disable / list
User login
Incident add / edit / close / escalate / list



SQL Database and ER Diagram

See below





ER Diagram

┌────────────────────────────┐
│          USER              │
├────────────────────────────┤
│ Id (PK, int)               │
│ Username (string, unique)  │
│ PasswordHash (string)      │
│ Role ("Admin" | "User")    │
│ IsActive (bool)            │
└──────────────┬─────────────┘
               │ 1
               │ reports / handles
               │ N
┌──────────────▼─────────────┐
│         INCIDENT           │
├────────────────────────────┤
│ Id (PK, int)               │
│ ReporterUserId (FK→User.Id)│
│ HandlerUserId (FK→User.Id) │
│ Severity (string, def:low) │
│ Status (string, def:open)  │
│ CVE (string, nullable)     │
│ SystemName (string, null)  │
│ Description (string)       │
│ CreatedAt (datetime)       │
│ UpdatedAt (datetime?)      │
│ ClosedAt (datetime?)       │
│ EscalationLevel (int,0)    │
└────────────────────────────┘




Example Console Usage

=== SIMS Console ===
1) Login
2) View Incidents
3) Report Incident
4) Escalate Incident
5) Close Incident
6) Exit


Typical flow:

Login as admin (admin / Admin123!).
Add or disable users.
Login as user and report an incident.
Admin lists and escalates or closes it.



API Overview



Method
Endpoint
Description




POST
/api/auth/login
Login, returns user/role


POST
/api/users
Admin adds user


GET
/api/users
Admin lists users


PATCH
/api/users/{id}/disable
Disable user


POST
/api/incidents
Report new incident


GET
/api/incidents
List incidents


GET
/api/incidents/{id}
Get one incident


PATCH
/api/incidents/{id}
Edit incident


PATCH
/api/incidents/{id}/close
Close incident


POST
/api/incidents/{id}/escalate
Escalate incident


GET
/api/logs
Admin view last logs (optional)





Logging Explanation

Implemented via ILogService and RedisLogService.
Stored in Redis list sims:logs.
Every major action in AuthController, UsersController, and IncidentsController calls LogAsync(level, message).



Version, License, Contributors, Roadmap, SAST
Version: 1.0
License: MIT (or university default)
Contributors:

Person A – Authentication, Users, Roles
Person B – Incidents, Escalation, ER Diagram
Person C – Redis Logging, Console App, Docker, Documentation

Roadmap:

Add JWT authentication
Add email notifications on escalation
Add web dashboard

SAST / Code Quality:


Semgrep scan run on all files.


Result: 2 minor findings (Dockerfile root user).


Fixed by adding:

USER non-root
ENTRYPOINT ["dotnet", "sims.dll"]


and

USER non-root
ENTRYPOINT ["dotnet", "SimsConsole.dll"]

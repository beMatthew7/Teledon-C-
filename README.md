# Teledon Charity Management System - C#

Teledon is a C# implementation of the charity case management project developed for the Software Design and Programming Environments course. The project follows the Teledon assignment and evolves across weekly milestones, from the domain model and repository layer to client-server communication, gRPC networking and REST client testing.

## Features

- Charity case, donor, volunteer and donation domain model.
- Repository layer for SQLite persistence.
- Avalonia desktop client for the volunteer workflow.
- Concurrent JSON socket server and client.
- gRPC networking support.
- REST client used for testing charity case endpoints.
- Layered architecture with separate model, persistence, services, networking, server and client projects.

## Project Structure

```text
Teledon.sln
TeledonModel/        Domain entities
TeledonPersistence/  Repository interfaces and database implementations
TeledonServices/     Service contracts and exceptions
TeledonNetworking/   JSON protocol, socket utilities and gRPC proxy
TeledonServer/       Server entry point and service implementation
TeledonClient/       Avalonia desktop client
TeledonClientRest/   REST client for endpoint testing
Teledon/             Earlier Avalonia application version
```

## Branch Organization

The repository history is organized by weekly milestones:

| Branch | Milestone |
| --- | --- |
| `week3` | Domain classes and repository interfaces |
| `week4` | Database repositories and logging |
| `week-8` | Client-server architecture |
| `week-9` | gRPC communication |
| `week-11` | REST client testing |
| `main` | Latest stable version |

## Technologies

- C#
- .NET
- Avalonia
- SQLite
- JSON socket communication
- gRPC
- REST client with `HttpClient`

## Build

From the repository root:

```bash
dotnet build Teledon.sln
```

The projects currently target `.NET 10.0`, so the matching SDK must be installed locally.

## Running

Start the JSON server:

```bash
dotnet run --project TeledonServer/TeledonServer.csproj
```

Start the desktop client:

```bash
dotnet run --project TeledonClient/TeledonClient.csproj
```

Run the REST client tests against a running REST API:

```bash
dotnet run --project TeledonClientRest/TeledonClientRest.csproj
```

## Repository Notes

Generated folders such as `bin`, `obj`, IDE metadata and local user files are ignored. The repository is intended to preserve all milestone branches and their original commit history while using `main` as the primary branch for the latest version.

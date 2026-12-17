# GeoPoints

![CI](https://github.com/DixieW/GeoPoints/actions/workflows/ci.yml/badge.svg)

A small REST API in C# / .NET 11 that stores locations and answers two GIS questions:
which location is closest to a point, and which locations are within X km of it.

I built this to get hands-on with ASP.NET Core minimal APIs, dependency injection and unit testing, Docker and Kubernetes.

## Endpoints

| Method | Route | What it does |
| --- | --- | --- |
| GET | `/locations` | List all locations |
| GET | `/locations/{id}` | Get one location, 404 if it doesn't exist |
| GET | `/locations/closest?latitude=..&longitude=..` | The single closest location to a point |
| GET | `/locations/nearby?latitude=..&longitude=..&radiusKm=..` | All locations within `radiusKm` of a point |
| POST | `/locations` | Add a location (validated), returns 201 with the new location |
| DELETE | `/locations/{id}` | Delete a location, 204 or 404 |

Examples:

```http
POST /locations
Content-Type: application/json

{ "name": "Amersfoort", "latitude": 52.156, "longitude": 5.387 }
```

```http
GET /locations/nearby?latitude=52.156&longitude=5.387&radiusKm=25
```

## Run it

Needs the .NET 11 SDK.

```bash
dotnet run --project src/GeoPoints.Api
dotnet test
```

## Run with Docker

The `Dockerfile` is a multi-stage build: the .NET SDK image publishes the app, and only the output is copied into the smaller ASP.NET runtime image. The container listens on port 8080, because it runs as a non-root user (ports below 1024 need root on Linux).

Build and run it yourself:

```bash
docker build -t geopoints .
docker run --rm -p 8080:8080 geopoints
```

Or pull the published image from GitHub Container Registry. The CI pipeline builds and pushes it automatically after the tests pass on every push to `main` (Continuous Deployment), tagged `latest` and with the commit SHA:

```bash
docker run --rm -p 8080:8080 ghcr.io/dixiew/geopoints:latest
```

Then open `http://localhost:8080/locations`.

## Run on Kubernetes

The `k8s/` folder has a Deployment (runs the image from GitHub Container Registry) and a ClusterIP Service (port 80 → container port 8080). I tested it on a local cluster (kind, via Docker Desktop).

```bash
kubectl apply -f k8s/
kubectl get pods
kubectl port-forward svc/geopoints 8080:80
```

Then open `http://localhost:8080/locations`.

Note: storage is in-memory, so each pod has its own data. With more than one replica, a location you POST only exists on the pod that handled the request. A shared database fixes that (see Next steps).

## Design choices

- **Repository behind an interface.** Endpoints only know `ILocationRepository`. Right now it's an in-memory version, but swapping in a database (e.g. PostgreSQL) means one new class and one line in `Program.cs`.
- **Haversine instead of Pythagoras.** The earth is round, so straight-line math on latitude/longitude gets more wrong the further apart two points are. Haversine calculates the distance over the earth's surface.
- **The server makes the Ids.** `CreateLocationRequest` has no Id on purpose, so clients can't pick or overwrite one. Ids come from `Interlocked.Increment`, which is thread-safe and never reuses an Id after a delete.
- **Validation returns a list of errors** instead of throwing, so the API can send all problems back at once as a 400.

## Tests

xUnit tests for the distance calculator, the repository and the request validation. Some of them were written to catch real bugs I hit along the way:

- Id reuse after a delete (my first version used `Keys.Max() + 1`)
- `NaN` coordinates slipping through validation (every comparison with NaN is false)

The tests run on every push with GitHub Actions.

## How I used AI

- GitHub Copilot for code completion and blueprints.
- Claude AI for overall planning, coaching, documentation creation, code validation.

## What I did

- I wrote and debugged the code myself; AI explained concepts and reviewed my code, which is how I found the Id-reuse and NaN bugs.
- The API endpoints were drafted by me. 
- Committed in small steps, so the history shows my corrections.

## Next steps

- PostgreSQL + PostGIS instead of in-memory storage (in progress: Entity Framework Core and the DbContext are in place)
- Return the distance with each result in `nearby`, this lets me order the results by query request.
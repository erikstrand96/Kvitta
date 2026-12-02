[![CI](https://github.com/erikstrand96/Kvitta/actions/workflows/CI.yml/badge.svg?branch=master)](https://github.com/erikstrand96/Kvitta/actions/workflows/CI.yml)&nbsp;

> **Note:** This project is intended solely for learning and development purposes and is not production-ready.

**Tech Stack**</br>
.NET 11, React 19.3 </br>
PostgreSQL

**Run Locally on Linux or macOS**</br>

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), Node.js 24+, and Docker (Docker Engine on Linux or Docker Desktop on macOS). The commands below work in Bash or Zsh on either platform.

Start a PostgreSQL 16 container for local development:

```bash
docker volume create kvitta-db-data
docker run --name kvitta-db --detach \
  --publish 127.0.0.1:54333:5432 \
  --env POSTGRES_USER=postgres \
  --env POSTGRES_PASSWORD=my-password \
  --env POSTGRES_DB=my-database \
  --volume kvitta-db-data:/var/lib/postgresql/data \
  postgres:16
```

Build the React frontend assets from its separate `Web` project:

```bash
npm ci --prefix Web
npm run build --prefix Web
```

Configure the connection string and run the API:

```bash
export KvittaDbConnection='Host=localhost;Port=54333;Database=my-database;Username=postgres;Password=my-password'
dotnet run --project Kvitta/Kvitta.csproj --launch-profile http
```

The Kvitta frontend and API are available at [http://localhost:5209](http://localhost:5209), and Swagger UI is at [http://localhost:5209/swagger](http://localhost:5209/swagger). The `http` launch profile sets the environment to Development; the database migrations are applied automatically at startup.

For live frontend development, run `npm run dev --prefix Web` in a separate terminal and open [http://localhost:5173](http://localhost:5173). Vite proxies API requests to the local .NET app on port 5209.

To stop and restart the database container:

```bash
docker stop kvitta-db
docker start kvitta-db
```

The `kvitta-db-data` Docker volume keeps database data when the container is stopped or removed. Change the sample password before using this setup for anything beyond local development.

**Run Locally on Windows (PowerShell)**</br>

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), Node.js 24+, and Docker Desktop configured to use Linux containers. Run the following commands in PowerShell from the project root.

Start a PostgreSQL 16 container for local development:

```powershell
docker volume create kvitta-db-data
docker run --name kvitta-db --detach --publish 127.0.0.1:54333:5432 --env POSTGRES_USER=postgres --env POSTGRES_PASSWORD=my-password --env POSTGRES_DB=my-database --volume kvitta-db-data:/var/lib/postgresql/data postgres:16
```

Build the React frontend assets from its separate `Web` project:

```powershell
npm ci --prefix Web
npm run build --prefix Web
```

Configure the connection string and run the API:

```powershell
$env:KvittaDbConnection = 'Host=localhost;Port=54333;Database=my-database;Username=postgres;Password=my-password'
dotnet run --project Kvitta/Kvitta.csproj --launch-profile http
```

The Kvitta frontend and API are available at [http://localhost:5209](http://localhost:5209), and Swagger UI is at [http://localhost:5209/swagger](http://localhost:5209/swagger). The `http` launch profile sets the environment to Development; the database migrations are applied automatically at startup. The connection-string environment variable is scoped to the current PowerShell session, so set it again in any new terminal where you run the API.

For live frontend development, run `npm run dev --prefix Web` in a separate PowerShell terminal and open [http://localhost:5173](http://localhost:5173). Vite proxies API requests to the local .NET app on port 5209.

To stop and restart the database container:

```powershell
docker stop kvitta-db
docker start kvitta-db
```

The `kvitta-db-data` Docker volume keeps database data when the container is stopped or removed. Change the sample password before using this setup for anything beyond local development.

**Run with Docker Compose**</br>

Create a `.env` file in the project root with the database name and password:

```dotenv
POSTGRES_DATABASE=kvitta
POSTGRES_PASSWORD=change-me
```

Build and start the application and PostgreSQL database:

```bash
docker compose up --build -d
```

Compose builds the React client with the root `Dockerfile` and serves it from the API container. The application is available at [http://localhost:8338](http://localhost:8338), with Swagger UI at [http://localhost:8338/swagger](http://localhost:8338/swagger). Stop the services with `docker compose down`; the `kvitta_db` volume retains database data. To also remove the database data, run `docker compose down --volumes`.

**Kubernetes Deployment**</br>

Kubernetes manifests are available in `deploy/kubernetes` and are managed through Kustomize.

The deployment creates:

- Namespace: `kvitta`
- API deployment and service (`api-deploy`, `api-svc` on port 8080)
- PostgreSQL deployment and service (`db-deploy`, `db-svc` on port 5432)
- Persistent volume claim for PostgreSQL data (`db-pvc`)
- Kubernetes secret containing database credentials (`kvitta-secret`)

**1. Configure Secrets & Storage**

Before deploying, update `deploy/kubernetes/secret.yaml` with your database password (ensuring the password matches across both keys):

```yaml
stringData:
  POSTGRES_PASSWORD: "your-password"
  KvittaDbConnection: "Host=db-svc;Port=5432;Database=kvitta;Username=postgres;Password=your-password"
```

*Note: If your cluster requires an explicit StorageClass, uncomment and specify `storageClassName` in `deploy/kubernetes/db-pvc.yaml`.*

**2. Deploy**

Apply all resources using Kustomize:

```bash
kubectl apply -k deploy/kubernetes
```

**3. Verify Status**

Check that pods, deployments, and services in the `kvitta` namespace are running and healthy:

```bash
kubectl get all -n kvitta
```

**4. Access the API**

Port-forward the API service to access it locally on port 8080:

```bash
kubectl port-forward -n kvitta svc/api-svc 8080:8080
```

The API will then be available at `http://localhost:8080`.

**5. Teardown**

To tear down all resources and remove the `kvitta` namespace:

```bash
kubectl delete -k deploy/kubernetes
```

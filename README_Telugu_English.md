# Candidate Management API – .NET 8 + SQL Server + GitHub Actions

## Project features
- Candidate CRUD: Id, Name, Salary, Technology
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core + SQL Server
- xUnit unit tests (EF Core InMemory)
- GitHub Actions CI: Restore → Build → Test

## 1. Required software
- Visual Studio 2022 (ASP.NET and web development workload)
- .NET 8 SDK
- SQL Server 2022 and SSMS
- Git
- GitHub account

## 2. Create database
Open SSMS and execute:

```sql
CREATE DATABASE CandidateManagementDb;
GO
```

The default connection string is in `src/CandidateManagement.Api/appsettings.json`.
If your SQL Server instance is not `localhost`, update `Server=...`.
For SQL authentication, use a local secret/environment variable instead of committing a password.

## 3. Run locally
Open `CandidateManagement.sln` in Visual Studio 2022, set `CandidateManagement.Api` as Startup Project, then run:

```bash
dotnet restore
dotnet run --project src/CandidateManagement.Api
```

Open the Swagger URL shown in the terminal. On first run, create the table using EF Core:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/CandidateManagement.Api
dotnet ef database update --project src/CandidateManagement.Api
```

If `dotnet-ef` is already installed, use `dotnet tool update --global dotnet-ef`.

## 4. Try the API
POST `/api/Candidates` with JSON:

```json
{
  "name": "Ravi Kumar",
  "salary": 650000,
  "technology": ".NET Core"
}
```

Other endpoints:
- GET `/api/Candidates`
- GET `/api/Candidates/1`
- PUT `/api/Candidates/1`
- DELETE `/api/Candidates/1`

## 5. Run unit tests
From the solution folder:

```bash
dotnet test CandidateManagement.sln
```

Tests use EF Core InMemory, so unit tests do not need a running SQL Server.

## 6. GitHub Actions CI/CD practical
This project includes `.github/workflows/dotnet-ci.yml`.

1. Create a new empty GitHub repository named `CandidateManagement-CICD`.
2. Extract this ZIP.
3. Open terminal in the extracted project folder and run:

```bash
git init
git add .
git commit -m "Initial Candidate Management API with CI pipeline"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/CandidateManagement-CICD.git
git push -u origin main
```

4. GitHub → your repository → **Actions**.
5. Open **.NET CI** workflow. It should run automatically after push.
6. Green tick means Restore, Build and Test passed. Red cross means a step failed; open that step's logs, fix the issue, commit and push again.

## CI vs CD – important
- Continuous Integration (CI): every push/PR automatically restores packages, builds code and runs tests.
- Continuous Delivery/Deployment (CD): after CI passes, a separate deployment job publishes/releases the app to a server/cloud.
- This ZIP implements CI (build + unit tests). It does NOT deploy to IIS/Azure automatically. Deployment needs a target server, credentials/secrets and environment-specific configuration. Never commit passwords or publish credentials.

## Telugu quick explanation
- **Restore:** project కి కావాల్సిన NuGet packages download అవుతాయి.
- **Build:** code compile అవుతుంది; compile errors ఉంటే pipeline fail అవుతుంది.
- **Test:** xUnit test cases run అవుతాయి; test fail అయితే pipeline fail అవుతుంది.
- **Push:** local code GitHub కి upload అవుతుంది.
- **GitHub Actions:** push/PR వచ్చినప్పుడు workflow automatic గా run అవుతుంది.
- **Green tick:** CI checks pass అయ్యాయి. **Red cross:** logs చూసి error fix చేయాలి.

## Suggested practice
1. Add a new field (Email) to Candidate.
2. Add validation and one more unit test.
3. Push changes and observe the workflow run again.
4. Next phase: add CD deployment to IIS or Azure App Service after choosing your hosting target.

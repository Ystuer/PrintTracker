# ── Build stage: has the full SDK ──
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project files first, so "restore" is cached when only code changes
COPY src/PrintTracker.Domain/*.csproj src/PrintTracker.Domain/
COPY src/PrintTracker.Application/*.csproj src/PrintTracker.Application/
COPY src/PrintTracker.Infrastructure/*.csproj src/PrintTracker.Infrastructure/
COPY src/PrintTracker.Api/*.csproj src/PrintTracker.Api/
RUN dotnet restore src/PrintTracker.Api/PrintTracker.Api.csproj

# Then the code, and publish
COPY src/ src/
RUN dotnet publish src/PrintTracker.Api/PrintTracker.Api.csproj -c Release -o /app --no-restore

# ── Runtime stage: only what's needed to run ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "PrintTracker.Api.dll"]
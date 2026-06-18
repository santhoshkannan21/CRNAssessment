# Stage 1: Build Environment
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copy solution file if exists, and all project files reproducing the directory structure
COPY src/Domain/Domain.csproj ./src/Domain/
COPY src/Application/Application.csproj ./src/Application/
COPY src/Infrastructure/Infrastructure.csproj ./src/Infrastructure/
COPY src/API/API.csproj ./src/API/

# Restore NuGet packages
RUN dotnet restore ./src/API/API.csproj

# Copy everything else and build the release artifacts
COPY . ./
RUN dotnet publish ./src/API/API.csproj -c Release -o /app/out

# Stage 2: Runtime Environment
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build-env /app/out .

# Expose the ports matching your launch settings
EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "API.dll"]
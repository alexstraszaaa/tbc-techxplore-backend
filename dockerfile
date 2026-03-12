FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY EventManagementApi/*.csproj ./EventManagementApi/
COPY *.sln ./

# Restore dependencies
RUN dotnet restore EventManagementApi/EventManagementApi.csproj

# Copy the rest of the source code
COPY EventManagementApi/ ./EventManagementApi/

# Publish
RUN dotnet publish EventManagementApi/EventManagementApi.csproj -c Release -o /app/publish

# 2. Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "EventManagementApi.dll"]  

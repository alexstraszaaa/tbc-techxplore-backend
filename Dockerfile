FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Copy ALL .csproj files first for efficient caching
COPY ["Declaration.API/Declaration.API.csproj", "Declaration.API/"]
COPY ["Declaration.Persistence/Declaration.Persistence.csproj", "Declaration.Persistence/"]
# Add any other project files here (e.g., Domain, Application)

# 2. Restore dependencies for the main project
RUN dotnet restore "Declaration.API/Declaration.API.csproj"

# 3. Copy the entire source code tree
COPY . .

# 4. Build the API project
WORKDIR "/src/Declaration.API"
RUN dotnet build "Declaration.API.csproj" -c Release -o /app/build
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["Test-Calendar.csproj", "./"]
RUN dotnet restore "./Test-Calendar.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "Test-Calendar.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Test-Calendar.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser:appuser /app
USER appuser

EXPOSE 80
EXPOSE 443

HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost/health || exit 1

ENTRYPOINT ["dotnet", "Test-Calendar.dll"]
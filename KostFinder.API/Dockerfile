# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files for layer caching
COPY ["KostFinder.API/KostFinder.API.csproj", "KostFinder.API/"]
COPY ["KostFinder.Application/KostFinder.Application.csproj", "KostFinder.Application/"]
COPY ["KostFinder.Domain/KostFinder.Domain.csproj", "KostFinder.Domain/"]
COPY ["KostFinder.Infrastructure/KostFinder.Infrastructure.csproj", "KostFinder.Infrastructure/"]

RUN dotnet restore "KostFinder.API/KostFinder.API.csproj"

# Copy source code
COPY KostFinder.API/ KostFinder.API/
COPY KostFinder.Application/ KostFinder.Application/
COPY KostFinder.Domain/ KostFinder.Domain/
COPY KostFinder.Infrastructure/ KostFinder.Infrastructure/

WORKDIR /src/KostFinder.API
RUN dotnet publish "KostFinder.API.csproj" \
    -c Release \
    -r linux-x64 \
    --no-self-contained \
    -o /app/publish \
    /p:UseAppHost=false \
    /p:DebugType=None

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

# Install fontconfig for SkiaSharp on Linux
RUN apt-get update && apt-get install -y --no-install-recommends \
    libfontconfig1 \
    && rm -rf /var/lib/apt/lists/*

# Create storage directories and set ownership for non-root app user ($APP_UID is 1654 in .NET 8)
RUN mkdir -p /app/Storage/Images && chown -R $APP_UID:$APP_UID /app

USER $APP_UID

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .

ENTRYPOINT ["dotnet", "KostFinder.API.dll"]

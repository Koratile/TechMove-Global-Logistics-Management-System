# ── Stage 1: Build ──────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first (layer cache: only invalidated when .csproj changes)
COPY TechMoveGLMS.Shared/TechMoveGLMS.Shared.csproj TechMoveGLMS.Shared/
COPY TechMoveGLMS.API/TechMoveGLMS.API.csproj TechMoveGLMS.API/

RUN dotnet restore TechMoveGLMS.API/TechMoveGLMS.API.csproj

# Copy source and publish
COPY TechMoveGLMS.Shared/ TechMoveGLMS.Shared/
COPY TechMoveGLMS.API/ TechMoveGLMS.API/

WORKDIR /src/TechMoveGLMS.API
RUN dotnet publish -c Release -o /app/publish --no-restore

# ── Stage 2: Runtime ─────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Create uploads directory for PDFs
RUN mkdir -p /app/Uploads/Contracts

COPY --from=build /app/publish .

# Run as non-root user for security
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

EXPOSE 8080
ENTRYPOINT ["dotnet", "TechMoveGLMS.API.dll"]

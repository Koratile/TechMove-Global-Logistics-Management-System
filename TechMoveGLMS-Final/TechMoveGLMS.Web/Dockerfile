# ── Stage 1: Build ──────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TechMoveGLMS.Shared/TechMoveGLMS.Shared.csproj TechMoveGLMS.Shared/
COPY TechMoveGLMS.Web/TechMoveGLMS.Web.csproj TechMoveGLMS.Web/

RUN dotnet restore TechMoveGLMS.Web/TechMoveGLMS.Web.csproj

COPY TechMoveGLMS.Shared/ TechMoveGLMS.Shared/
COPY TechMoveGLMS.Web/ TechMoveGLMS.Web/

WORKDIR /src/TechMoveGLMS.Web
RUN dotnet publish -c Release -o /app/publish --no-restore

# ── Stage 2: Runtime ─────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

EXPOSE 8080
ENTRYPOINT ["dotnet", "TechMoveGLMS.Web.dll"]

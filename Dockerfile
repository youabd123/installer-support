FROM node:24-bookworm-slim AS frontend-build
WORKDIR /frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src/backend
COPY backend/InstallerSupport.API/InstallerSupport.API.csproj InstallerSupport.API/
COPY backend/InstallerSupport.Application/InstallerSupport.Application.csproj InstallerSupport.Application/
COPY backend/InstallerSupport.Domain/InstallerSupport.Domain.csproj InstallerSupport.Domain/
COPY backend/InstallerSupport.Infrastructure/InstallerSupport.Infrastructure.csproj InstallerSupport.Infrastructure/
RUN dotnet restore InstallerSupport.API/InstallerSupport.API.csproj
COPY backend/ ./
RUN dotnet publish InstallerSupport.API/InstallerSupport.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=backend-build /app/publish .
COPY --from=frontend-build /frontend/dist ./wwwroot
USER $APP_UID
ENTRYPOINT ["dotnet", "InstallerSupport.API.dll"]
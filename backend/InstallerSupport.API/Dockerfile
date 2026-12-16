FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY InstallerSupport.API/InstallerSupport.API.csproj InstallerSupport.API/
COPY InstallerSupport.Application/InstallerSupport.Application.csproj InstallerSupport.Application/
COPY InstallerSupport.Domain/InstallerSupport.Domain.csproj InstallerSupport.Domain/
COPY InstallerSupport.Infrastructure/InstallerSupport.Infrastructure.csproj InstallerSupport.Infrastructure/

RUN dotnet restore InstallerSupport.API/InstallerSupport.API.csproj

COPY . .
RUN dotnet publish InstallerSupport.API/InstallerSupport.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "InstallerSupport.API.dll"]
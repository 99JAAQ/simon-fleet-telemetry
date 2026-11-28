FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Fleet.Api/Fleet.Api.csproj src/Fleet.Api/
RUN dotnet restore src/Fleet.Api/Fleet.Api.csproj

COPY src/Fleet.Api/ src/Fleet.Api/
RUN dotnet publish src/Fleet.Api/Fleet.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Fleet.Api.dll"]
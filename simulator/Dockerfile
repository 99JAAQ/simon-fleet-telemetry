FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Fleet.Simulator/Fleet.Simulator.csproj Fleet.Simulator/
RUN dotnet restore Fleet.Simulator/Fleet.Simulator.csproj

COPY Fleet.Simulator/ Fleet.Simulator/
RUN dotnet publish Fleet.Simulator/Fleet.Simulator.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

USER $APP_UID
ENTRYPOINT ["dotnet", "Fleet.Simulator.dll"]
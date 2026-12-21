FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY nuget.config ./
COPY src/ShipmentOps.Api/ShipmentOps.Api.csproj src/ShipmentOps.Api/
RUN dotnet restore src/ShipmentOps.Api/ShipmentOps.Api.csproj

COPY src/ShipmentOps.Api/ src/ShipmentOps.Api/
RUN dotnet publish src/ShipmentOps.Api/ShipmentOps.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ShipmentOps.Api.dll"]
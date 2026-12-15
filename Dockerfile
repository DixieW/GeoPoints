FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY src/GeoPoints.Api/GeoPoints.Api.csproj src/GeoPoints.Api/
RUN dotnet restore src/GeoPoints.Api/GeoPoints.Api.csproj
COPY src/ src/
RUN dotnet publish src/GeoPoints.Api/GeoPoints.Api.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "GeoPoints.Api.dll"]
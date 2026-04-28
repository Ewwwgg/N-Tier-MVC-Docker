FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["GameCatalog.csproj", "."]
RUN dotnet restore "./GameCatalog.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "GameCatalog.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GameCatalog.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GameCatalog.dll"]

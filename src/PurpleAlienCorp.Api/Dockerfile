FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/PurpleAlienCorp.Api/PurpleAlienCorp.Api.csproj", "src/PurpleAlienCorp.Api/"]
COPY ["src/modules/catalog/PurpleAlienCorp.Catalog.Contracts/PurpleAlienCorp.Catalog.Contracts.csproj", "src/modules/catalog/PurpleAlienCorp.Catalog.Contracts/"]
COPY ["src/modules/catalog/PurpleAlienCorp.Catalog.Infrastructure/PurpleAlienCorp.Catalog.Infrastructure.csproj", "src/modules/catalog/PurpleAlienCorp.Catalog.Infrastructure/"]
COPY ["src/modules/catalog/PurpleAlienCorp.Catalog.Application/PurpleAlienCorp.Catalog.Application.csproj", "src/modules/catalog/PurpleAlienCorp.Catalog.Application/"]
COPY ["src/modules/catalog/PurpleAlienCorp.Catalog.Domain/PurpleAlienCorp.Catalog.Domain.csproj", "src/modules/catalog/PurpleAlienCorp.Catalog.Domain/"]
COPY ["src/shared/PurpleAlienCorp.Shared/PurpleAlienCorp.Shared.csproj", "src/PurpleAlienCorp.Shared/"]
COPY ["src/shared/PurpleAlienCorp.Shared.Domain/PurpleAlienCorp.Shared.Domain.csproj", "src/PurpleAlienCorp.Shared.Domain/"]
COPY ["src/shared/PurpleAlienCorp.Shared.Application/PurpleAlienCorp.Shared.Application.csproj", "src/shared/PurpleAlienCorp.Shared.Application/"]
COPY ["src/shared/PurpleAlienCorp.Shared.Infrastructure/PurpleAlienCorp.Shared.Infrastructure.csproj", "src/shared/PurpleAlienCorp.Shared.Infrastructure/"]
COPY ["src/shared/PurpleAlienCorp.Shared/PurpleAlienCorp.Shared.csproj", "src/shared/PurpleAlienCorp.Shared/"]
RUN dotnet restore "src/PurpleAlienCorp.Api/PurpleAlienCorp.Api.csproj"
COPY . .
WORKDIR "/src/src/PurpleAlienCorp.Api"
RUN dotnet build "PurpleAlienCorp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PurpleAlienCorp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PurpleAlienCorp.Api.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Lab5.Presentation/Lab5.Presentation.csproj", "src/Lab5.Presentation/"]
COPY ["src/Lab5.Application/Lab5.Application.csproj", "src/Lab5.Application/"]
COPY ["src/Lab5.Domain/Lab5.Domain.csproj", "src/Lab5.Domain/"]
COPY ["src/Lab5.DataAccess.InMemory/Lab5.DataAccess.InMemory.csproj", "src/Lab5.DataAccess.InMemory/"]
COPY ["src/Lab5.DataAccess.Postgres/Lab5.DataAccess.Postgres.csproj", "src/Lab5.DataAccess.Postgres/"]
RUN dotnet restore "src/Lab5.Presentation/Lab5.Presentation.csproj"
COPY . .
WORKDIR "/src/Lab5.Presentation"
RUN dotnet build "./Lab5.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Lab5.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Lab5.Presentation.dll"]

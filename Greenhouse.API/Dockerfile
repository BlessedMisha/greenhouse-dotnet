# Збирання: SDK-образ, відновлення пакетів і публікація
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY Greenhouse.Domain/Greenhouse.Domain.csproj Greenhouse.Domain/
COPY Greenhouse.Infrastructure/Greenhouse.Infrastructure.csproj Greenhouse.Infrastructure/
COPY Greenhouse.Infrastructure.Postgres/Greenhouse.Infrastructure.Postgres.csproj Greenhouse.Infrastructure.Postgres/
COPY Greenhouse.Services/Greenhouse.Services.csproj Greenhouse.Services/
COPY Greenhouse.API/Greenhouse.API.csproj Greenhouse.API/
RUN dotnet restore Greenhouse.API/Greenhouse.API.csproj
COPY Greenhouse.Domain/ Greenhouse.Domain/
COPY Greenhouse.Infrastructure/ Greenhouse.Infrastructure/
COPY Greenhouse.Infrastructure.Postgres/ Greenhouse.Infrastructure.Postgres/
COPY Greenhouse.Services/ Greenhouse.Services/
COPY Greenhouse.API/ Greenhouse.API/
RUN dotnet publish Greenhouse.API/Greenhouse.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Запуск: лише runtime, без SDK
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
# Значення за замовчуванням для локального запуску контейнера (SQLite у томі /data).
# У Render їх перевизначають змінні середовища: Database__Provider=Postgres,
# ConnectionStrings__GreenhouseDatabase=<Internal Database URL>, ASPNETCORE_URLS=http://0.0.0.0:10000
ENV ASPNETCORE_URLS=http://+:8080 \
    ConnectionStrings__GreenhouseDatabase="Data Source=/data/greenhouse.db"
VOLUME /data
EXPOSE 8080
ENTRYPOINT ["dotnet", "Greenhouse.API.dll"]

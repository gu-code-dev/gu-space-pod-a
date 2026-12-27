
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY global.json Directory.Build.props ./

COPY src/GuSpace.Domain/GuSpace.Domain.csproj src/GuSpace.Domain/
COPY src/GuSpace.Application/GuSpace.Application.csproj src/GuSpace.Application/
COPY src/GuSpace.ML/GuSpace.ML.csproj src/GuSpace.ML/
COPY src/GuSpace.Infrastructure/GuSpace.Infrastructure.csproj src/GuSpace.Infrastructure/
COPY src/GuSpace.Api/GuSpace.Api.csproj src/GuSpace.Api/

RUN dotnet restore src/GuSpace.Api/GuSpace.Api.csproj

COPY . .

RUN dotnet publish src/GuSpace.Api/GuSpace.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

USER root

RUN apt-get update \
    && apt-get install -y --no-install-recommends wget \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "GuSpace.Api.dll"]

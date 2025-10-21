FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base-env

USER app
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://*:8080



FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env

ARG VERSION=1.0.0

WORKDIR /src

COPY ./src/*.csproj .
RUN dotnet restore ./*.csproj --runtime linux-musl-x64

COPY ./src/ .
RUN dotnet build -c Release ./*.csproj \
    --runtime linux-musl-x64 \
    /p:Version=${VERSION}

RUN dotnet publish ./*.csproj \
    -c Release \
    --runtime linux-musl-x64 \
    --no-build \
    --no-restore \
    --self-contained false \
    /p:UseAppHost=false \
    -o /publish



FROM base-env AS run-env

COPY --from=build-env /publish .

ENTRYPOINT ["dotnet", "Demo.HealthCheck.Api.dll"]

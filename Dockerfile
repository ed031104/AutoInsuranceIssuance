
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["AutoInsuranceIssuance/AutoInsuranceIssuance.csproj", "AutoInsuranceIssuance/"]
COPY ["AutoInsuranceIssuance.Application/AutoInsuranceIssuance.Application.csproj", "AutoInsuranceIssuance.Application/"]
COPY ["AutoInsuranceIssuance.Domain/AutoInsuranceIssuance.Domain.csproj", "AutoInsuranceIssuance.Domain/"]
COPY ["AutoInsuranceIssuance.Infrastructure/AutoInsuranceIssuance.Infrastructure.csproj", "AutoInsuranceIssuance.Infrastructure/"]

RUN dotnet restore "AutoInsuranceIssuance/AutoInsuranceIssuance.csproj"

COPY . .
WORKDIR "/src/AutoInsuranceIssuance"

RUN dotnet build "./AutoInsuranceIssuance.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release

RUN dotnet publish "./AutoInsuranceIssuance.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Docker

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "AutoInsuranceIssuance.dll"]

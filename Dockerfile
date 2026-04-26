FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY CleaningRotationReminder.csproj ./
RUN dotnet restore CleaningRotationReminder.csproj

COPY . ./
RUN dotnet publish CleaningRotationReminder.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates tzdata \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish ./

ENV DOTNET_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "CleaningRotationReminder.dll"]

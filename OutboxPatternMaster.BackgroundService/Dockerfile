FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["OutboxPatternMaster.BackgroundService/OutboxPatternMaster.BackgroundService.csproj", "OutboxPatternMaster.BackgroundService/"]
COPY ["OutboxPatternMaster.Application/OutboxPatternMaster.Application.csproj", "OutboxPatternMaster.Application/"]
COPY ["OutboxPatternMaster.Infrastructure/OutboxPatternMaster.Infrastructure.csproj", "OutboxPatternMaster.Infrastructure/"]
COPY ["OutboxPatternMaster.Domain/OutboxPatternMaster.Domain.csproj", "OutboxPatternMaster.Domain/"]
RUN dotnet restore "OutboxPatternMaster.BackgroundService/OutboxPatternMaster.BackgroundService.csproj"
COPY . .
WORKDIR "/src/OutboxPatternMaster.BackgroundService"
RUN dotnet build "OutboxPatternMaster.BackgroundService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OutboxPatternMaster.BackgroundService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OutboxPatternMaster.BackgroundService.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["OutboxPatternMaster.API/OutboxPatternMaster.API.csproj", "OutboxPatternMaster.API/"]
COPY ["OutboxPatternMaster.Application/OutboxPatternMaster.Application.csproj", "OutboxPatternMaster.Application/"]
COPY ["OutboxPatternMaster.Infrastructure/OutboxPatternMaster.Infrastructure.csproj", "OutboxPatternMaster.Infrastructure/"]
COPY ["OutboxPatternMaster.Domain/OutboxPatternMaster.Domain.csproj", "OutboxPatternMaster.Domain/"]
RUN dotnet restore "OutboxPatternMaster.API/OutboxPatternMaster.API.csproj"
COPY . .
WORKDIR "/src/OutboxPatternMaster.API"
RUN dotnet build "OutboxPatternMaster.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OutboxPatternMaster.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OutboxPatternMaster.API.dll"]

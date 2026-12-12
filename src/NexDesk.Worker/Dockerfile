FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy Directory.Build.props and Directory.Packages.props for CPM
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]

COPY ["src/NexDesk.Worker/NexDesk.Worker.csproj", "src/NexDesk.Worker/"]
COPY ["src/NexDesk.Application/NexDesk.Application.csproj", "src/NexDesk.Application/"]
COPY ["src/NexDesk.Domain/NexDesk.Domain.csproj", "src/NexDesk.Domain/"]
COPY ["src/NexDesk.Contracts/NexDesk.Contracts.csproj", "src/NexDesk.Contracts/"]
COPY ["src/NexDesk.Infrastructure/NexDesk.Infrastructure.csproj", "src/NexDesk.Infrastructure/"]
RUN dotnet restore "./src/NexDesk.Worker/NexDesk.Worker.csproj"
COPY . .
WORKDIR "/src/src/NexDesk.Worker"
RUN dotnet build "./NexDesk.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./NexDesk.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NexDesk.Worker.dll"]

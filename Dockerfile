FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SmartCampusAnnouncementSystem.sln ./
COPY src/SmartCampus.Domain/SmartCampus.Domain.csproj src/SmartCampus.Domain/
COPY src/SmartCampus.Application/SmartCampus.Application.csproj src/SmartCampus.Application/
COPY src/SmartCampus.Infrastructure/SmartCampus.Infrastructure.csproj src/SmartCampus.Infrastructure/
COPY src/SmartCampus.Presentation/SmartCampus.Presentation.csproj src/SmartCampus.Presentation/
RUN dotnet restore SmartCampusAnnouncementSystem.sln

COPY src/ src/
RUN dotnet publish src/SmartCampus.Presentation/SmartCampus.Presentation.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./
COPY client ./client

EXPOSE 10000
CMD ["sh", "-c", "dotnet SmartCampus.Presentation.dll --urls http://0.0.0.0:${PORT:-10000}"]

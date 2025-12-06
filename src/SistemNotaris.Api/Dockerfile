FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/SistemNotaris.Api/SistemNotaris.Api.csproj", "src/SistemNotaris.Api/"]
RUN dotnet restore "./src/SistemNotaris.Api/./SistemNotaris.Api.csproj"
COPY . .

WORKDIR "/src/src/SistemNotaris.Api"

RUN dotnet build "./SistemNotaris.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.9
RUN dotnet restore

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SistemNotaris.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
USER root

COPY --from=mcr.microsoft.com/dotnet/sdk:9.0 /usr/share/dotnet /usr/share/dotnet
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

COPY --from=publish /app/publish .
COPY entrypoint.sh .
RUN chmod +x entrypoint.sh
ENV ASPNETCORE_ENVIRONMENT=Development
ENTRYPOINT ["/app/entrypoint.sh"]

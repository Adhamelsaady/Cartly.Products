FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build context is the repository root (D:\Projects\Cartly.Products):
#   docker build -f src/Cartly.Products.Api/Dockerfile -t cartly-products-api .
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Cartly.Products.Api/Cartly.Products.Api.csproj", "src/Cartly.Products.Api/"]
COPY ["src/Cartly.Products.Core/Cartly.Products.Core.csproj", "src/Cartly.Products.Core/"]
COPY ["src/Cartly.Products.Infrastructure/Cartly.Products.Infrastructure.csproj", "src/Cartly.Products.Infrastructure/"]
RUN dotnet restore "src/Cartly.Products.Api/Cartly.Products.Api.csproj"
COPY . .
WORKDIR "/src/src/Cartly.Products.Api"
RUN dotnet build "./Cartly.Products.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Cartly.Products.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cartly.Products.Api.dll"]

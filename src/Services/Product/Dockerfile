# Product Service Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["src/BuildingBlocks/Common/Common/Common.csproj", "src/BuildingBlocks/Common/Common/"]
COPY ["src/BuildingBlocks/EventBus/EventBus/EventBus.csproj", "src/BuildingBlocks/EventBus/EventBus/"]
COPY ["src/Services/Product/Product.Domain/Product.Domain/Product.Domain.csproj", "src/Services/Product/Product.Domain/Product.Domain/"]
COPY ["src/Services/Product/Product.Application/Product.Application/Product.Application.csproj", "src/Services/Product/Product.Application/Product.Application/"]
COPY ["src/Services/Product/Product.Infrastructure/Product.Infrastructure/Product.Infrastructure.csproj", "src/Services/Product/Product.Infrastructure/Product.Infrastructure/"]
COPY ["src/Services/Product/Product.API/Product.API/Product.API.csproj", "src/Services/Product/Product.API/Product.API/"]

RUN dotnet restore "src/Services/Product/Product.API/Product.API/Product.API.csproj"

# Copy source code
COPY . .

WORKDIR "/src/src/Services/Product/Product.API/Product.API"
RUN dotnet build "Product.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Product.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Product.API.dll"]

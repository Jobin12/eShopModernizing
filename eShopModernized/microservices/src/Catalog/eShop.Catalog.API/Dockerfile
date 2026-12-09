FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Catalog/eShop.Catalog.API/eShop.Catalog.API.csproj", "src/Catalog/eShop.Catalog.API/"]
COPY ["src/Catalog/eShop.Catalog.Application/eShop.Catalog.Application.csproj", "src/Catalog/eShop.Catalog.Application/"]
COPY ["src/Catalog/eShop.Catalog.Domain/eShop.Catalog.Domain.csproj", "src/Catalog/eShop.Catalog.Domain/"]
COPY ["src/Catalog/eShop.Catalog.Infrastructure/eShop.Catalog.Infrastructure.csproj", "src/Catalog/eShop.Catalog.Infrastructure/"]
RUN dotnet restore "src/Catalog/eShop.Catalog.API/eShop.Catalog.API.csproj"
COPY . .
WORKDIR "/src/src/Catalog/eShop.Catalog.API"
RUN dotnet build "eShop.Catalog.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "eShop.Catalog.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "eShop.Catalog.API.dll"]

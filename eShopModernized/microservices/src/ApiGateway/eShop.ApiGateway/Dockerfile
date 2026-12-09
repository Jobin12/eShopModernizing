FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ApiGateway/eShop.ApiGateway/eShop.ApiGateway.csproj", "src/ApiGateway/eShop.ApiGateway/"]
RUN dotnet restore "src/ApiGateway/eShop.ApiGateway/eShop.ApiGateway.csproj"
COPY . .
WORKDIR "/src/src/ApiGateway/eShop.ApiGateway"
RUN dotnet build "eShop.ApiGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "eShop.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "eShop.ApiGateway.dll"]

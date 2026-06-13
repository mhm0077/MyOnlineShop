FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["MyOnlineShop/MyOnlineShop.csproj", "MyOnlineShop/"]
COPY ["MyOnlineShop.Client/MyOnlineShop.Client.csproj", "MyOnlineShop.Client/"]
RUN dotnet restore "MyOnlineShop/MyOnlineShop.csproj"

COPY . .
RUN dotnet publish "MyOnlineShop/MyOnlineShop.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "MyOnlineShop.dll"]

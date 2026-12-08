FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Shop/painter_Shop.csproj Shop/
RUN dotnet restore Shop/painter_Shop.csproj
COPY Shop/ Shop/
WORKDIR /src/Shop
RUN dotnet publish painter_Shop.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "painter_Shop.dll"]

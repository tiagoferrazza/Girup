# --- Build ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaura primeiro só os .csproj (melhor cache de camadas)
COPY Girup.sln .
COPY src/Girup.Domain/*.csproj src/Girup.Domain/
COPY src/Girup.Application/*.csproj src/Girup.Application/
COPY src/Girup.Infrastructure/*.csproj src/Girup.Infrastructure/
COPY src/Girup.Api/*.csproj src/Girup.Api/
RUN dotnet restore src/Girup.Api/Girup.Api.csproj

# Copia o restante e publica
COPY . .
RUN dotnet publish src/Girup.Api/Girup.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# --- Runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Girup.Api.dll"]

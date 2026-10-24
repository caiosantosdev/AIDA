# 1. Estágio de compilação (Build)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
# Copia apenas os arquivos de projeto necessários (para cache do Docker)
COPY CardGenerator.Domain/*.csproj ./CardGenerator.Domain/
COPY CardGenerator.Application/*.csproj ./CardGenerator.Application/
COPY CardGenerator.Infrastructure/*.csproj ./CardGenerator.Infrastructure/
COPY CardGenerator.API/*.csproj ./CardGenerator.API/
# Restaura apenas o projeto da API e suas dependências de produção
RUN dotnet restore CardGenerator.API/CardGenerator.API.csproj
# Copia o restante do código-fonte
COPY . ./
# Publica os binários otimizados de produção
RUN dotnet publish CardGenerator.API/CardGenerator.API.csproj -c Release -o /app/publish /p:UseAppHost=false
# 2. Estágio de execução (Runtime enxuto de produção)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "CardGenerator.API.dll"]
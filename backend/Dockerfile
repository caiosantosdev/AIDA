FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

# Copia apenas os arquivos de projeto necessários para cache do Docker
COPY CardGenerator.Domain/*.csproj ./CardGenerator.Domain/
COPY CardGenerator.Application/*.csproj ./CardGenerator.Application/
COPY CardGenerator.Infrastructure/*.csproj ./CardGenerator.Infrastructure/
COPY CardGenerator.API/*.csproj ./CardGenerator.API/

# Restaura apenas o projeto da API e suas dependências de produção
RUN dotnet restore CardGenerator.API/CardGenerator.API.csproj

# Copia o restante do código-fonte
COPY . ./

EXPOSE 8080

CMD ["dotnet", "watch", "--project", "CardGenerator.API/CardGenerator.API.csproj", "run", "--no-launch-profile"]

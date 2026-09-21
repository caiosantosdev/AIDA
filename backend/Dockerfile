FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

# Copy solution and project files first to leverage build cache
COPY CardGenerator.slnx ./
COPY CardGenerator.API/*.csproj ./CardGenerator.API/
COPY CardGenerator.Application/*.csproj ./CardGenerator.Application/
COPY CardGenerator.Domain/*.csproj ./CardGenerator.Domain/
COPY CardGenerator.Infrastructure/*.csproj ./CardGenerator.Infrastructure/

RUN dotnet restore CardGenerator.slnx

# Copy remaining source files
COPY . ./

EXPOSE 8080

CMD ["dotnet", "watch", "--project", "CardGenerator.API/CardGenerator.API.csproj", "run", "--no-launch-profile"]


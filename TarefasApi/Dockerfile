# Fase de compilação
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia todos os ficheiros da pasta atual para dentro do container
COPY . .

# Restaura e publica a aplicação
RUN dotnet restore
RUN dotnet publish -c Release -o out

# Fase de execução
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Define a porta (Render usa 10000 por padrão)
EXPOSE 10000
ENV ASPNETCORE_URLS=http://+:10000

# Executa a sua DLL
ENTRYPOINT ["dotnet", "TarefasApi.dll"]
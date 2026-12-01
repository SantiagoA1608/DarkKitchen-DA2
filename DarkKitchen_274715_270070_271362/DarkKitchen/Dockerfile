FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln .
COPY Dominio/Dominio.csproj Dominio/
COPY IDataAccess/IDataAccess.csproj IDataAccess/
COPY DataAccess/DataAccess.csproj DataAccess/
COPY ILogicaNegocio/ILogicaNegocio.csproj ILogicaNegocio/
COPY LogicaNegocio/LogicaNegocio.csproj LogicaNegocio/
COPY WebAPI/WebAPI.csproj WebAPI/

RUN dotnet restore WebAPI/WebAPI.csproj

COPY Dominio/ Dominio/
COPY IDataAccess/ IDataAccess/
COPY DataAccess/ DataAccess/
COPY ILogicaNegocio/ ILogicaNegocio/
COPY LogicaNegocio/ LogicaNegocio/
COPY WebAPI/ WebAPI/

WORKDIR /src/WebAPI
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=build /src/WebAPI/Plugins ./Plugins

ENTRYPOINT ["dotnet", "WebAPI.dll"]
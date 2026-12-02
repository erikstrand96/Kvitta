FROM node:24-alpine AS frontend
WORKDIR /src/Web
COPY ["Web/package.json", "Web/package-lock.json", "./"]
RUN npm ci
COPY ["Web/", "./"]
RUN npm run build

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8338

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Kvitta/Kvitta.csproj", "Kvitta/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
RUN dotnet restore "Kvitta/Kvitta.csproj"
COPY . .
COPY --from=frontend /src/Kvitta/wwwroot/ /src/Kvitta/wwwroot/
WORKDIR "/src/Kvitta"
RUN dotnet build "Kvitta.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Kvitta.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Kvitta.dll"]

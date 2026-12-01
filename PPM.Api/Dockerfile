FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5235

ENV ASPNETCORE_URLS=http://+:5235

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["PPM.Api/PPM.Api.csproj", "PPM.Api/"]
COPY ["PPM.Shared/PPM.Shared.csproj", "PPM.Shared/"]
RUN dotnet restore "PPM.Api/PPM.Api.csproj"
COPY . .
WORKDIR "/src/PPM.Api"
RUN dotnet build "PPM.Api.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "PPM.Api.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PPM.Api.dll"]

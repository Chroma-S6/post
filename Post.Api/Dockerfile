FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Post.Api/Post.Api.csproj", "Post.Api/"]
COPY ["Post.Contract/Post.Contract.csproj", "Post.Contract/"]
COPY ["Post.Data/Post.Data.csproj", "Post.Data/"]
COPY ["Post.UseCases/Post.UseCases.csproj", "Post.UseCases/"]
COPY ["Post.Domain/Post.Domain.csproj", "Post.Domain/"]
COPY ["nuget.config", "nuget.config"]
RUN dotnet restore "Post.Api/Post.Api.csproj"
COPY . .
WORKDIR "/src/Post.Api"
RUN dotnet build "Post.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Post.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Post.Api.dll"]
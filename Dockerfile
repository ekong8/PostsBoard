FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /app
COPY PostsBoard.csproj .
RUN dotnet restore PostsBoard.csproj
COPY . .
RUN dotnet publish PostsBoard.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS runtime
WORKDIR /app
COPY --from=build /app/out .
ENV ASPNETCORE_ENVIRONMENT=Production
# Render가 PORT를 정해 주면 그 포트를, 없으면 5000번을 씁니다.
CMD ASPNETCORE_URLS=http://*:${PORT:-5000} exec dotnet PostsBoard.dll

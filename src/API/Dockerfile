# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy sln and csproj files first (better layer caching)
COPY ./sims.sln .
COPY ./src/API/sims.csproj ./src/API/
COPY ./src/Infrastructure/Infrastructure.csproj ./src/Infrastructure/

# restore API (will pull in Infrastructure)
RUN dotnet restore ./src/API/sims.csproj

# now copy the actual source
COPY ./src ./src

# publish API
RUN dotnet publish ./src/API/sims.csproj -c Release -o /out

# Run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "sims.dll"]  

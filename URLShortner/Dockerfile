# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["URLShortner/URLShortner.csproj", "URLShortner/"]
RUN dotnet restore "URLShortner/URLShortner.csproj"

# Copy the rest of the files and build
COPY . .
WORKDIR "/src/URLShortner"
RUN dotnet build "URLShortner.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "URLShortner.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
# Force the app to listen on port 80 to match Azure's default expectation
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
EXPOSE 443
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "URLShortner.dll"]

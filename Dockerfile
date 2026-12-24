FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore first so this layer stays cached until the dependencies change.
COPY Directory.Build.props Directory.Packages.props ./
COPY src/RecipeBook.Domain/RecipeBook.Domain.csproj src/RecipeBook.Domain/
COPY src/RecipeBook.Api/RecipeBook.Api.csproj src/RecipeBook.Api/
RUN dotnet restore src/RecipeBook.Api/RecipeBook.Api.csproj

COPY src/ src/
RUN dotnet publish src/RecipeBook.Api/RecipeBook.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "RecipeBook.Api.dll"]

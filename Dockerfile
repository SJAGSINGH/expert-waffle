FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /source
COPY . .
# Tell .NET to look inside the TV folder specifically
RUN dotnet publish TV/TV.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "TV.dll"]

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY HormiguitaExpress.slnx ./
COPY src/Hormiguita.Domain/Hormiguita.Domain.csproj src/Hormiguita.Domain/
COPY src/Hormiguita.Application/Hormiguita.Application.csproj src/Hormiguita.Application/
COPY src/Hormiguita.Infrastructure/Hormiguita.Infrastructure.csproj src/Hormiguita.Infrastructure/
COPY src/Hormiguita.Api/Hormiguita.Api.csproj src/Hormiguita.Api/
RUN dotnet restore src/Hormiguita.Api/Hormiguita.Api.csproj
COPY src/ src/
RUN dotnet publish src/Hormiguita.Api/Hormiguita.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Hormiguita.Api.dll"]
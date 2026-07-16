FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CleanArchitect.slnx", "./"]
COPY ["CleanArchitect.MVC/CleanArchitect.MVC.csproj", "CleanArchitect.MVC/"]
COPY ["CleanArchitect.Application/CleanArchitect.Application.csproj", "CleanArchitect.Application/"]
COPY ["CleanArchitect.Common/CleanArchitect.Common.csproj", "CleanArchitect.Common/"]
COPY ["CleanArchitect.Domain/CleanArchitect.Domain.csproj", "CleanArchitect.Domain/"]
COPY ["CleanArchitect.Infrastructure/CleanArchitect.Infrastructure.csproj", "CleanArchitect.Infrastructure/"]

RUN dotnet restore "CleanArchitect.MVC/CleanArchitect.MVC.csproj"

COPY . .
RUN dotnet publish "CleanArchitect.MVC/CleanArchitect.MVC.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "CleanArchitect.MVC.dll"]

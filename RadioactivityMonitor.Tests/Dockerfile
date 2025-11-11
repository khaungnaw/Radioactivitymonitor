FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /app
COPY . ./
RUN dotnet restore
CMD ["dotnet", "test", "RadioactivityMonitor.Tests/RadioactivityMonitor.Tests.csproj", "--logger:console;verbosity=detailed"]
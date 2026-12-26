FROM mcr.microsoft.com/dotnet/sdk:10.0.405-alpine3.25
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 DOTNET_PROCESSOR_COUNT=4
WORKDIR /app
COPY src/Brightpane/Brightpane.csproj src/Brightpane/packages.lock.json src/Brightpane/
COPY tests/Brightpane.Tests/Brightpane.Tests.csproj tests/Brightpane.Tests/packages.lock.json tests/Brightpane.Tests/
RUN dotnet restore tests/Brightpane.Tests --locked-mode
COPY . .
RUN dotnet build tests/Brightpane.Tests -c Release --no-restore -m:4 -v quiet
CMD ["sh", "run-tests.sh"]

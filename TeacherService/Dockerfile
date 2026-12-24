# Start the build stage from the SDK image (has the compiler) and name it "build".
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Set /src as the working folder inside the image; later commands run here.
WORKDIR /src

# Copy only the project file first, so the next step can be cached.
COPY *.csproj ./

# Download NuGet packages. This layer is reused until the .csproj changes.
RUN dotnet restore

# Now copy the rest of the source code (minus what .dockerignore excludes).
COPY . ./

# Compile an optimized Release build and put the output in /app/publish.
RUN dotnet publish -c Release -o /app/publish --no-restore

# Start a fresh, small runtime image (no compiler) for the final container.
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Set /app as the working folder in the final image.
WORKDIR /app

# Copy only the published output from the build stage; the SDK is left behind.
COPY --from=build /app/publish .

# Document that the app listens on 8080 (the default port in .NET 8+ images).
EXPOSE 8080

# Switch from root to the non-root user built into the official image.
USER $APP_UID

# The command that runs when the container starts.
ENTRYPOINT ["dotnet", "TeacherService.dll"]
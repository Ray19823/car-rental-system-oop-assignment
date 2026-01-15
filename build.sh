#!/bin/zsh
# Clean and build the .NET solution, always using the correct .sln file

echo "Cleaning solution..."
dotnet clean MyApp.sln

echo "Building solution..."
dotnet build MyApp.sln

echo "Build complete."

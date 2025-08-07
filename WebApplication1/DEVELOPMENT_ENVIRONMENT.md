# Development Environment Setup Guide

## 1. Install .NET SDK

### Windows
1. Download the latest .NET 8.0 SDK from [Microsoft's .NET download page](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Run the installer and follow the on-screen instructions
3. Verify installation by opening a new Command Prompt and running:
   ```bash
   dotnet --version
   ```
   You should see the installed .NET version (e.g., 8.0.100).

### macOS/Linux
1. Follow the instructions for your specific distribution at [Microsoft's .NET installation guide](https://docs.microsoft.com/dotnet/core/install/)
2. Verify installation by running:
   ```bash
   dotnet --version
   ```

## 2. Set Up IDE

### Option A: Visual Studio 2022 (Recommended for Windows)
1. Download Visual Studio 2022 Community Edition from [Visual Studio Downloads](https://visualstudio.microsoft.com/downloads/)
2. Run the installer and select these workloads:
   - "ASP.NET and web development"
   - ".NET desktop development"
   - "Azure development" (optional)
3. Click "Install" and wait for the installation to complete

### Option B: VS Code (Cross-platform)
1. Download VS Code from [code.visualstudio.com](https://code.visualstudio.com/)
2. Install the following extensions:
   - C# Dev Kit (ms-dotnettools.csdevkit)
   - C# (ms-dotnettools.csharp)
   - .NET Core Tools (ms-dotnettools.vscode-dotnet-pack)
   - NuGet Package Manager (jmrog.vscode-nuget-package-manager)
   - IntelliCode (VisualStudioExptTeam.vscodeintellicode)

## 3. Configure Git Repository

### Initialize Git Repository
1. Open a terminal in your project root directory
2. Run the following commands:
   ```bash
   # Initialize git repository
   git init
   
   # Create a .gitignore file for .NET
   dotnet new gitignore
   
   # Stage all files
   git add .
   
   # Make initial commit
   git commit -m "Initial commit: Project setup with Clean Architecture"
   ```

### Connect to Remote Repository (GitHub/GitLab/Azure DevOps)
1. Create a new repository on your preferred Git hosting service
2. Add the remote repository:
   ```bash
   git remote add origin <repository-url>
   git branch -M main
   git push -u origin main
   ```

## 4. Install Additional Tools (Recommended)

### Database Tools
- [SQL Server Management Studio (SSMS)](https://aka.ms/ssmsfullsetup) or
- [Azure Data Studio](https://docs.microsoft.com/sql/azure-data-studio/download-azure-data-studio)

### API Testing
- [Postman](https://www.postman.com/downloads/) or
- [Thunder Client](https://www.thunderclient.com/) (VS Code extension)

### Containerization (Optional)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

## 5. Verify Setup

1. Open the solution in your IDE
2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```
3. Build the solution:
   ```bash
   dotnet build
   ```
4. Run the Web project:
   ```bash
   cd EGovernmentSystem.Web
   dotnet run
   ```
5. Open a browser and navigate to `https://localhost:5001` or `http://localhost:5000`

## Troubleshooting

- If you get HTTPS errors, trust the development certificate:
  ```bash
  dotnet dev-certs https --trust
  ```
- For permission issues, run your IDE as Administrator (Windows) or use `sudo` (macOS/Linux)
- If you encounter NuGet package issues, clear the NuGet cache:
  ```bash
  dotnet nuget locals all --clear
  ```

## TaskGenerator

### Prérequis
- **Windows**
- **.NET SDK** installé (`dotnet --version`)

### Compiler (Debug, usage quotidien)
Depuis la racine du repo :

```powershell
dotnet build .\TaskGenerator.sln
```

### Compiler en Release (quand tu en as besoin)
À lancer depuis la racine du repo avant de distribuer l’exe ou de tester une build optimisée :

```powershell
dotnet build .\TaskGenerator.sln -c Release
```

Puis lancer l’application Windows :

```powershell
& ".\WindowsGenerator\bin\Release\WindowsGenerator.exe"
```

Compiler uniquement le projet UI en Release :

```powershell
dotnet build .\WindowsGenerator\WindowsGenerator.csproj -c Release
```

Tests en Release (optionnel) :

```powershell
dotnet test .\TaskGenerator.sln -c Release
```

### Lancer les tests

```powershell
dotnet test .\TaskGenerator.sln
```

### Exécuter l’application console (`TaskApp`)

```powershell
dotnet run --project .\TaskApp\TaskApp.csproj
```

### Exécuter l’application Windows (`WindowsGenerator`)
Le projet `WindowsGenerator` cible **.NET Framework 4.8** (type `WinExe`) : selon la version du SDK, `dotnet run` peut refuser de le lancer.

**Debug** (après `dotnet build`) :

```powershell
& ".\WindowsGenerator\bin\Debug\WindowsGenerator.exe"
```

**Release** (après `dotnet build .\TaskGenerator.sln -c Release`) :

```powershell
& ".\WindowsGenerator\bin\Release\WindowsGenerator.exe"
```

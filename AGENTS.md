# MenuMaster - Agent Instructions

## Project Structure

This is a **multi-project .NET Windows Forms application** with 5 distinct projects:

- **View/** - UI layer (Windows Forms)
- **MenuMaster/** - Main project entry point
- **LogicaNegocio/** - Business logic layer (Cls*Ln classes)
- **Entidades/** - Domain entities/models (Cls* classes)
- **AccesoDatos/** - Data access layer

## Build & Run Commands

```bash
# Build all projects
dotnet build

# Run the application
dotnet run --project MenuMaster/MenuMaster.csproj

# Debug from Visual Studio
# Set startup project to MenuMaster (not View)
```

## Key Architecture Facts

1. **Entry point is `View\Program.cs`** - launches the main form, but startup project must be MenuMaster
2. **5-layer architecture**: UI → Business Logic → Entities → Data Access
3. **Business logic classes follow Cls*Ln naming** (e.g., `ClsUsuariosLn`, `ClsPedidosLn`)
4. **Entity classes follow Cls* naming** (e.g., `ClsUsuario`, `ClsPedido`)
5. **.NET Framework 4.7.2** - not .NET Core; use `dotnet run --project MenuMaster/MenuMaster.csproj`

## Common Pitfalls

- Don't run from `View/` project directly - it's not the main entry point
- Business logic is in separate namespace/project, not mixed with UI code
- Data access uses `ClsDataBase.cs` as central connection handler

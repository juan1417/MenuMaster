# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that an .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade Entidades\Entidades.csproj
4. Upgrade AccesoDatos\ClsAccesoDatos.csproj
5. Upgrade MenuMaster\MenuMaster.csproj
6. Upgrade LogicaNegocio\LogicaNegocio.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

Table below contains projects that do belong to the dependency graph for selected projects and should not be included in the upgrade.

| Project name                                   | Description                 |
|:-----------------------------------------------|:---------------------------:|

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### Entidades\Entidades.csproj modifications

Project properties changes:
  - Convert project file to SDK-style
  - Target framework should be changed from `.NETFramework,Version=v4.8` to `net8.0`

#### AccesoDatos\ClsAccesoDatos.csproj modifications

Project properties changes:
  - Convert project file to SDK-style
  - Target framework should be changed from `.NETFramework,Version=v4.8` to `net8.0`

#### MenuMaster\MenuMaster.csproj modifications

Project properties changes:
  - Convert project file to SDK-style
  - Target framework should be changed from `.NETFramework,Version=v4.7.2` to `net8.0`

#### LogicaNegocio\LogicaNegocio.csproj modifications

Project properties changes:
  - Convert project file to SDK-style
  - Target framework should be changed from `.NETFramework,Version=v4.8` to `net8.0-windows`
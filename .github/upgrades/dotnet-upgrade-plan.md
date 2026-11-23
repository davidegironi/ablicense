# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade ABLicenseShowMachineHash/ABLicenseShowMachineHash.csproj
4. Upgrade ABLicenseCheck/ABLicenseCheck.csproj
5. Upgrade ABLicenseManager/ABLicenseManager.csproj
6. Upgrade ABLicenseGenerateRSAKeyParams/ABLicenseGenerateRSAKeyParams.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Aggregate NuGet packages modifications across all projects

| Package Name              | Current Version | New Version  | Description                         |
|:---------------------------|:---------------:|:------------:|:------------------------------------|
| DG.AdvancedDataGridView    | 1.1.25411.9     | 1.2.32219.20 | Recommended replacement for compatibility with the target framework |

### Project upgrade details

#### ABLicenseShowMachineHash/ABLicenseShowMachineHash.csproj modifications

Project properties changes:
- Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0`.

#### ABLicenseCheck/ABLicenseCheck.csproj modifications

Project properties changes:
- Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0-windows`, following the ABLogger Windows Forms reference project.

NuGet packages changes:
- `DG.AdvancedDataGridView` should be updated from `1.1.25411.9` to `1.2.32219.20` for compatibility with the target framework.

#### ABLicenseManager/ABLicenseManager.csproj modifications

Project properties changes:
- Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0-windows`, following the ABLogger Windows Forms reference project.

NuGet packages changes:
- `DG.AdvancedDataGridView` should be updated from `1.1.25411.9` to `1.2.32219.20` for compatibility with the target framework.

#### ABLicenseGenerateRSAKeyParams/ABLicenseGenerateRSAKeyParams.csproj modifications

Project properties changes:
- Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0`.

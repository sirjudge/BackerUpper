# Description
CLI TUI Application for managing configuration files across devices

# Updating Entity Framework Database Types
## Overview
- Any time a C# Class has it's properties/fields updated a new data migration must be performed
- I've chosen Entity Framework for a higher knowledge cost but better maintainability for complex typing
- As long as the steps described below are taken there shouldn't be a huge amount of headache as entity framework does most of the work behind the scenes
## Creating a New Entity Framework Migration
1) Create a new Entity Framework (referred to as EF from here forwards for simplicity)
```shell
# command
dotnet ef migrations add {nameOfMigration} --projects Features/

# For example if we change the property `ExampleId` from an int
# to a guid you could do something similar to the following
dotnet ef migrations add ExampleIdIntToGuid
```
**
Note: If you see the following warning after running the migration Add you will see this warning. This means you've probably changed a properties type or removed a property from the class.

Please run ef migrations remove to undo the migration add you just created or review your changes to continue
**
```
An operation was scaffolded that may result in the loss of data. Please review the migration for accuracy.
```

2) Create Database + schema

## Using the CLI
```shell
dotnet run --project Cli/Cli.csproj path -- -a "backer-upper.sln"

```
Command Flags:
  -l, --list                          List all currently saved backup paths
  -a, --add <file or folder path>     Flag to add a new path
  -r, --remove <file or folder path>  Path of what you'd like to remove from your list of backups
  -?, -h, --help                      Show help and usage information

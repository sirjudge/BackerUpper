run:
	dotnet run --project Cli/Cli.csproj

build:
	dotnet clean
	dotnet build -m

test:
	dotnet test

db-update:
	dotnet ef database update --project Features/

list-files:
	dotnet run --project Cli/Cli.csproj path -- -l

add-file:
	dotnet run --project Cli/Cli.csproj path -- -a backer-upper.sln

run-backup:
	dotnet run --project Cli/Cli.csproj path -- -a backer-upper.sln

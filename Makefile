run:
	dotnet run --project Cli/Cli.csproj

build:
	dotnet clean
	dotnet build -m

test:
	dotnet test

dbUpdate:
	dotnet ef database update --project Features/

listFiles:
	dotnet run --project Cli/Cli.csproj path -- -l

addFile:
	dotnet run --project Cli/Cli.csproj path -- -a backer-upper.sln

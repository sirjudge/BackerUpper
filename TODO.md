Agent had the following suggestions to make

- Solid: solution builds cleanly (aside from NU1903); path add-file/list;
DB schema at latest applied migration on your machine; TUI shell
renders.

- Not done: restore, directory backups, path -r, real backup copy
correctness, no tests, no CI.

- Likely blockers to address first:
[Done]
1. dotnet ef migrations add ... to reconcile the pending model change (
        drop shadow CopyOptionsId) — currently make dbUpdate fails.
2. Call dbContext.Database.Migrate() (or document make dbUpdate) so
fresh installs work.


[ Currently Working On]
3. Fix FileAgent.CopyDirectory — it currently can delete the source
directory and copies the wrong paths; add returns, output-dir
creation, proper filePath/fileName handling, recursion, disposal.
Fix CopyFile missing return + per-file output path.
4. Directory add: don't call GetFileChecksum on directories (your own
        TODO); use proper Path.GetFileName, LastWriteTime, dedup.
5. Wire path -r to BackupFileDbHandler.RemoveBackupFile; fix
UpdateBackupFile (SaveChanges, same context); use FirstOrDefault;
parse options via parseResult.GetValue instead of Tokens[2].
6. Implement RestoreCommand + FileAgent Action.Restore, register it (
        and/or AddFileToBackupCommand); wire TUI Backup/Restore buttons to
real work.
7. Hardcode removal: BackupCommand.OutputPath, ThemeManager.
Theme="Dark"; bump SQLitePCLRaw.lib.e_sqlite3 past 2.1.11 (NU1903GHSA-2m69-gcr7-jv3q).
8. Resolve your own TODOs: --dryRun, --backupType/multiple
configurations, restore parity, BackupFilesCommand, LogView, FileDb
visibility.

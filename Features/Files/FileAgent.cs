using System.Security.Cryptography;

namespace Features.Files;

internal enum ItemType
{
    File,
    Directory,
}

public class FileAgent
{
    public int Run(CopyOptions options, List<BackupFile> copyList)
    {
        switch (options.Action)
        {
            case Action.Backup:
                foreach (var file in copyList)
                {
                    if (file.IsDirectory)
                        CopyDirectory(options, file);
                    else
                        CopyFile(options, file);
                }
                break;
            case Action.Restore:
                throw new NotImplementedException();
            default:
                LogEvent($"Error: {options.Action} Not supported");
                return 0;
        }
        return 1;
    }

    /// <summary>
    /// Copies the given File directory
    /// </summary>
    internal void CopyFile(CopyOptions option, BackupFile file)
    {
        if (!File.Exists(file.FilePath))
        {
            LogEvent("No work to be done, file does not exist");
        }

        if (File.Exists(option.OutputPath))
        {
            if (!option.Overwrite)
            {
                LogEvent(
                    $"File: {option.OutputPath} already exists and overwrite flag is set to false"
                );
                return;
            }
            File.Delete(option.OutputPath);
        }

        File.Copy(file.FilePath, option.OutputPath);
    }

    /// <summary>
    /// Copies the given directory
    /// </summary>
    internal static void CopyDirectory(CopyOptions options, BackupFile backupFile)
    {
        if (!Directory.Exists(backupFile.FilePath))
        {
            Directory.CreateDirectory(options.OutputPath);
        }

        if (!options.Overwrite)
        {
            LogEvent(
                    """
                    Directory already exists and overwrite is set to 
                    false so no work could be done
                    """
                    );
            return;
        }

        Directory.Delete(backupFile.FilePath);

        foreach (var filePath in Directory.GetFiles(backupFile.FilePath))
        {
            var file = File.Open(filePath, FileMode.Open);
            var fileName = file.Name;

            if (!file.CanRead)
            {
                throw new UnauthorizedAccessException(
                    $"File canRead attribute is set to false:{fileName}"
                );
            }

            //TODO: Maybe come back to this
            // if path is a directory (ie. folder1/folder2/
            // add to the backup path as a new directory to copy since we've already created
            // the parent at this point and can just evaluate this at the end.
            // technically we can be fancier and handle it recrusively here but this
            // solution is fine since I don't care about the order here
            if (backupFile.IsDirectory)
            {
                var newCopyOptions = options;
                newCopyOptions.OutputPath += backupFile.FileName;
            }

            var outputCopyPath = Path.Combine(options.OutputPath, backupFile.FilePath);
            File.Copy(backupFile.FilePath, outputCopyPath);
        }
    }

    /// <summary>
    /// Logs the directory or file copied along with some additional metadata
    /// </summary>
    internal static void LogEvent(string eventMessage)
    {
        Console.WriteLine(eventMessage);
    }

    //TODO: think about something because not sure if can get checksum of
    //a directory but doing it at a file level should be fine for now
    internal static string GetFileChecksum(string path)
    {
        using var md5 = MD5.Create();
        using var stream = File.OpenRead(path);
        return BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", "").ToLower();
    }

    public static void AddPathToBackup(string path)
    {
        try
        {
            var fileAttributes = File.GetAttributes(path);
            if (!fileAttributes.HasFlag(FileAttributes.Directory))
            {
                var backupFile = new BackupFile()
                {
                    FileName = Path.GetFileName(path),
                    BackUpId = Guid.NewGuid(),
                    FilePath = path,
                    LastModified = File.GetLastAccessTime(path),
                    DateAdded = DateTime.UtcNow,
                    FileHash = GetFileChecksum(path),
                    IsDirectory = false,
                };
                var db = new BackupFileDbHandler();
                db.AddBackupFile(backupFile);
            }
            else
            {
                var backupFile = new BackupFile()
                {
                    BackUpId = Guid.NewGuid(),
                    FileName = Path.GetDirectoryName(path),
                    FilePath = path,
                    LastModified = File.GetLastAccessTime(path),
                    DateAdded = DateTime.UtcNow,
                    FileHash = GetFileChecksum(path),
                    IsDirectory = true,
                };
                var db = new BackupFileDbHandler();
                db.AddBackupFile(backupFile);
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
        }
    }
}

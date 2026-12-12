using System;
using System.IO;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IBackupService
{
    Task<bool> CreateBackupAsync(string? backupPath = null);
    Task<bool> RestoreBackupAsync(string backupFilePath);
    string GetBackupPath();
}

public class BackupService : IBackupService
{
    private const string DefaultBackupFolder = @"C:\SupermarketPOS\Backups";
    private readonly string _connectionString;

    public BackupService(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public async Task<bool> CreateBackupAsync(string? backupPath = null)
    {
        return await Task.Run(() =>
        {
            try
            {
                var path = backupPath ?? DefaultBackupFolder;

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var backupFile = Path.Combine(path, $"SupermarketPOS_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

                // SQL Server backup command
                var backupQuery = $@"
                    BACKUP DATABASE [SupermarketPOS] 
                    TO DISK = N'{backupFile}' 
                    WITH INIT, COPY_ONLY, STATS = 10;
                ";

                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(backupQuery, connection))
                    {
                        command.CommandTimeout = 300;
                        command.ExecuteNonQuery();
                    }
                }

                return File.Exists(backupFile);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Backup error: {ex.Message}");
                return false;
            }
        });
    }

    public async Task<bool> RestoreBackupAsync(string backupFilePath)
    {
        return await Task.Run(() =>
        {
            try
            {
                if (!File.Exists(backupFilePath))
                    return false;

                var restoreQuery = $@"
                    ALTER DATABASE [SupermarketPOS] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    RESTORE DATABASE [SupermarketPOS] 
                    FROM DISK = N'{backupFilePath}' 
                    WITH REPLACE;
                    ALTER DATABASE [SupermarketPOS] SET MULTI_USER;
                ";

                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(restoreQuery, connection))
                    {
                        command.CommandTimeout = 300;
                        command.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Restore error: {ex.Message}");
                return false;
            }
        });
    }

    public string GetBackupPath()
    {
        return DefaultBackupFolder;
    }
}

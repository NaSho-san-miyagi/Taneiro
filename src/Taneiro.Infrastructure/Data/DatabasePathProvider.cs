using Microsoft.Data.Sqlite;

namespace Taneiro.Infrastructure.Data;

/// <summary>
/// SQLite データベースの保存先パスおよび接続文字列を一元管理するヘルパー。
/// </summary>
public static class DatabasePathProvider
{
    public const string AppFolderName = "Taneiro";
    public const string DatabaseFileName = "taneiro.db";

    public static string GetDefaultDatabasePath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, AppFolderName, DatabaseFileName);
    }

    public static string BuildConnectionString(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("データベースのファイルパスが指定されていません。", nameof(databasePath));
        }

        return new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();
    }

    public static void EnsureDirectoryExists(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("データベースのファイルパスが指定されていません。", nameof(databasePath));
        }

        var directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}


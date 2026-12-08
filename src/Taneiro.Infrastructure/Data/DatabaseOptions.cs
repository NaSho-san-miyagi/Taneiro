namespace Taneiro.Infrastructure.Data;

/// <summary>
/// データベース接続に関する設定オプション。
/// </summary>
public sealed class DatabaseOptions
{
    public required string DatabasePath { get; init; }

    public string ConnectionString => DatabasePathProvider.BuildConnectionString(DatabasePath);
}


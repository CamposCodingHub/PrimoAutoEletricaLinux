using System;
using System.IO;
using System.Data.SQLite;

namespace PrimoAutoEletricaAvalonia.Services;

public class LocalDataService
{
    private readonly string _databasePath;

    public LocalDataService(string? databasePath = null)
    {
        _databasePath = databasePath ?? Path.Combine(AppContext.BaseDirectory, "primoauto.sqlite");
        EnsureDatabase();
    }

    public string DatabasePath => _databasePath;

    public void EnsureDatabase()
    {
        if (!File.Exists(_databasePath))
        {
            SQLiteConnection.CreateFile(_databasePath);
            using var connection = new SQLiteConnection($"Data Source={_databasePath}");
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Configuracao (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Chave TEXT NOT NULL UNIQUE,
                    Valor TEXT NOT NULL
                );
                INSERT OR IGNORE INTO Configuracao (Chave, Valor) VALUES ('VersaoMigracao', '1');
            ";
            command.ExecuteNonQuery();
        }
    }

    public string? ReadSetting(string key)
    {
        using var connection = new SQLiteConnection($"Data Source={_databasePath}");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Valor FROM Configuracao WHERE Chave = @key";
        command.Parameters.AddWithValue("@key", key);
        var result = command.ExecuteScalar();
        return result?.ToString();
    }

    public void WriteSetting(string key, string value)
    {
        using var connection = new SQLiteConnection($"Data Source={_databasePath}");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Configuracao (Chave, Valor) VALUES (@key, @value)
            ON CONFLICT(Chave) DO UPDATE SET Valor = excluded.Valor;
        ";
        command.Parameters.AddWithValue("@key", key);
        command.Parameters.AddWithValue("@value", value);
        command.ExecuteNonQuery();
    }
}

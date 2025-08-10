using System.Data;
using Npgsql;
using ZLinq;

namespace PgBiyori.Components;

public class PgQuery : IDisposable
{
    private readonly NpgsqlConnection _connection;
    private bool disposedValue;

    public PgQuery(string connectionString)
    {
        _connection = new NpgsqlConnection(connectionString);
        _connection.Open();
    }

    public NpgsqlTransaction BeginTransaction()
    {
        return _connection.BeginTransaction();
    }

    protected NpgsqlCommand GenerateCommand(string sql, IDictionary<string, object>? param)
    {
        var cmd = _connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandType = CommandType.Text;
        if (param != null)
        {
            cmd.Parameters.AddRange(param.Select(x => new NpgsqlParameter(x.Key, x.Value)).ToArray());
        }
        return cmd;
    }

    public async Task<SqlResultRow?> GetFirstRowAsync(string sql, IDictionary<string, object> param)
    {
        var result = await GetSqlResultAsync(sql, param);
        return result.Rows?.FirstOrDefault();
    }

    public SqlResultRow? GetFirstRow(string sql, IDictionary<string, object> param)
    {
        return GetSqlResult(sql, param).Rows?.FirstOrDefault();
    }

    public int ExecuteNonQuery(string sql, IDictionary<string, object> param)
    {
        return GenerateCommand(sql, param).ExecuteNonQuery();
    }

    public async Task<int> ExecuteNonQueryAsync(string sql, IDictionary<string, object> param)
    {
        return await GenerateCommand(sql, param).ExecuteNonQueryAsync();
    }

    public object? ExecuteScalar(string sql, IDictionary<string, object> param)
    {
        return GenerateCommand(sql, param).ExecuteScalar();
    }

    public async Task<T?> ExecuteScalarAsync<T>(string sql, IDictionary<string, object> param)
    {
        var result = await GenerateCommand(sql, param).ExecuteScalarAsync();
        return (T?)result;
    }
    public async Task<object?> ExecuteScalarAsync(string sql, IDictionary<string, object> param)
    {
        return await GenerateCommand(sql, param).ExecuteScalarAsync();
    }

    public SqlResult GetSqlResult(string sql, IDictionary<string, object>? param)
    {
        using (var cmd = GenerateCommand(sql, param))
        using (var dr = cmd.ExecuteReader())
        {
            return new SqlResult(dr);
        }
    }

    public async Task<SqlResult> GetSqlResultAsync(string sql, IDictionary<string, object>? param)
    {
        using (var cmd = GenerateCommand(sql, param))
        using (var dr = await cmd.ExecuteReaderAsync())
        {
            return new SqlResult(dr);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // TODO: マネージド状態を破棄します (マネージド オブジェクト)
            }

            _connection?.Close();
            _connection?.Dispose();
            // TODO: アンマネージド リソース (アンマネージド オブジェクト) を解放し、ファイナライザーをオーバーライドします
            // TODO: 大きなフィールドを null に設定します
            disposedValue = true;
        }
    }

    // // TODO: 'Dispose(bool disposing)' にアンマネージド リソースを解放するコードが含まれる場合にのみ、ファイナライザーをオーバーライドします
    // ~PgQuery()
    // {
    //     // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
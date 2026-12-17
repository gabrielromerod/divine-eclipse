using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Divine.Persistence
{
    /// <summary>
    /// One shared SQLite connection guarded by a lock. It runs statements, reads rows and wraps
    /// several statements in a transaction. Use <c>Data Source=:memory:</c> for tests.
    /// </summary>
    public sealed class SqliteDatabase : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly object _gate = new object();
        private SqliteTransaction? _transaction;

        public SqliteDatabase(string connectionString)
        {
            _connection = new SqliteConnection(connectionString);
            _connection.Open();
            SchemaMigrations.Run(this);
            CatalogSeeder.Seed(this);
        }

        public int Execute(string sql, params (string name, object? value)[] args)
        {
            lock (_gate)
            {
                using SqliteCommand command = Prepare(sql, args);
                return command.ExecuteNonQuery();
            }
        }

        public object? Scalar(string sql, params (string name, object? value)[] args)
        {
            lock (_gate)
            {
                using SqliteCommand command = Prepare(sql, args);
                object? value = command.ExecuteScalar();
                return value == DBNull.Value ? null : value;
            }
        }

        public List<object?[]> Query(string sql, params (string name, object? value)[] args)
        {
            lock (_gate)
            {
                using SqliteCommand command = Prepare(sql, args);
                using SqliteDataReader reader = command.ExecuteReader();
                var rows = new List<object?[]>();
                while (reader.Read())
                {
                    var row = new object?[reader.FieldCount];
                    for (int i = 0; i < row.Length; i++) row[i] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    rows.Add(row);
                }
                return rows;
            }
        }

        /// <summary>Run <paramref name="work"/> all-or-nothing. Throwing rolls everything back.</summary>
        public T InTransaction<T>(Func<T> work)
        {
            lock (_gate)
            {
                if (_transaction != null) return work();
                _transaction = _connection.BeginTransaction();
                try
                {
                    T result = work();
                    _transaction.Commit();
                    return result;
                }
                catch
                {
                    _transaction.Rollback();
                    throw;
                }
                finally
                {
                    _transaction.Dispose();
                    _transaction = null;
                }
            }
        }

        public void Dispose() => _connection.Dispose();

        private SqliteCommand Prepare(string sql, (string name, object? value)[] args)
        {
            SqliteCommand command = _connection.CreateCommand();
            command.CommandText = sql;
            command.Transaction = _transaction;
            foreach (var (name, value) in args) command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return command;
        }
    }
}

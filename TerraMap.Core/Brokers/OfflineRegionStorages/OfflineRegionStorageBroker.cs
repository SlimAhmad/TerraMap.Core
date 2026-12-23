// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Core.Brokers.OfflineRegionStorages
{
    internal sealed class OfflineRegionStorageBroker : IOfflineRegionStorageBroker, IDisposable
    {
        private const string CreateTableSql = """
            CREATE TABLE IF NOT EXISTS OfflineRegions (
                Source TEXT NOT NULL,
                Id TEXT NOT NULL,
                Content TEXT NOT NULL,
                PRIMARY KEY (Source, Id));
            """;

        private const string InsertOrReplaceOfflineRegionSql = """
            INSERT OR REPLACE INTO OfflineRegions (Source, Id, Content)
            VALUES ($source, $id, $content);
            """;

        private const string SelectAllOfflineRegionsSql = """
            SELECT Content FROM OfflineRegions WHERE Source = $source ORDER BY rowid;
            """;

        private const string DeleteOfflineRegionSql = """
            DELETE FROM OfflineRegions WHERE Source = $source AND Id = $id;
            """;

        private readonly string connectionString;
        private readonly string source;

        public OfflineRegionStorageBroker(TerraMapConfiguration terraMapConfiguration)
        {
            var connectionStringBuilder = new SqliteConnectionStringBuilder();
            connectionStringBuilder.DataSource = terraMapConfiguration.TileStorageFilePath;
            this.connectionString = connectionStringBuilder.ToString();
            this.source = terraMapConfiguration.TileProvider.Name;
        }

        public async ValueTask<OfflineRegion> InsertOrReplaceOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default)
        {
            await using var connection = new SqliteConnection(this.connectionString);
            await OpenConnectionAsync(connection, cancellationToken);
            await using SqliteCommand command = connection.CreateCommand();
            command.CommandText = InsertOrReplaceOfflineRegionSql;
            command.Parameters.AddWithValue("$source", this.source);
            command.Parameters.AddWithValue("$id", offlineRegion.Id.ToString());
            command.Parameters.AddWithValue("$content", JsonSerializer.Serialize(offlineRegion));
            await command.ExecuteNonQueryAsync(cancellationToken);

            return offlineRegion;
        }

        public async ValueTask<List<OfflineRegion>> SelectAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default)
        {
            await using var connection = new SqliteConnection(this.connectionString);
            await OpenConnectionAsync(connection, cancellationToken);
            await using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectAllOfflineRegionsSql;
            command.Parameters.AddWithValue("$source", this.source);
            await using SqliteDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            var offlineRegions = new List<OfflineRegion>();

            while (await reader.ReadAsync(cancellationToken))
            {
                offlineRegions.Add(JsonSerializer.Deserialize<OfflineRegion>(reader.GetString(0)));
            }

            return offlineRegions;
        }

        public async ValueTask<OfflineRegion> DeleteOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default)
        {
            await using var connection = new SqliteConnection(this.connectionString);
            await OpenConnectionAsync(connection, cancellationToken);
            await using SqliteCommand command = connection.CreateCommand();
            command.CommandText = DeleteOfflineRegionSql;
            command.Parameters.AddWithValue("$source", this.source);
            command.Parameters.AddWithValue("$id", offlineRegion.Id.ToString());
            await command.ExecuteNonQueryAsync(cancellationToken);

            return offlineRegion;
        }

        public void Dispose()
        {
            using var connection = new SqliteConnection(this.connectionString);
            SqliteConnection.ClearPool(connection);
        }

        private static async ValueTask OpenConnectionAsync(
            SqliteConnection connection,
            CancellationToken cancellationToken)
        {
            await connection.OpenAsync(cancellationToken);
            await using SqliteCommand command = connection.CreateCommand();
            command.CommandText = CreateTableSql;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Core.Brokers.TileStorages
{
    internal sealed class TileStorageBroker : ITileStorageBroker, IDisposable
    {
        private const string CreateTableSql = """
            CREATE TABLE IF NOT EXISTS Tiles (
                Source TEXT NOT NULL,
                Zoom INTEGER NOT NULL,
                X INTEGER NOT NULL,
                Y INTEGER NOT NULL,
                Content BLOB NOT NULL,
                ContentType TEXT NULL,
                EntityTag TEXT NULL,
                ExpiresDate INTEGER NULL,
                PRIMARY KEY (Source, Zoom, X, Y));
            """;

        private const string InsertOrReplaceTileSql = """
            INSERT OR REPLACE INTO Tiles (Source, Zoom, X, Y, Content, ContentType, EntityTag, ExpiresDate)
            VALUES ($source, $zoom, $x, $y, $content, $contentType, $entityTag, $expiresDate);
            """;

        private const string SelectTileSql = """
            SELECT Content, ContentType, EntityTag, ExpiresDate FROM Tiles
            WHERE Source = $source AND Zoom = $zoom AND X = $x AND Y = $y;
            """;

        private const string DeleteTileSql = """
            DELETE FROM Tiles
            WHERE Source = $source AND Zoom = $zoom AND X = $x AND Y = $y;
            """;

        private readonly string connectionString;
        private readonly string source;

        public TileStorageBroker(TerraMapConfiguration terraMapConfiguration)
        {
            var connectionStringBuilder = new SqliteConnectionStringBuilder();
            connectionStringBuilder.DataSource = terraMapConfiguration.TileStorageFilePath;
            this.connectionString = connectionStringBuilder.ToString();
            this.source = terraMapConfiguration.TileProvider.Name;
        }

        public async ValueTask<Tile> InsertOrReplaceTileAsync(
            Tile tile,
            CancellationToken cancellationToken = default)
        {
            await using var connection = new SqliteConnection(this.connectionString);
            await OpenConnectionAsync(connection, cancellationToken);

            await using SqliteCommand command =
                CreateTileCommand(connection, InsertOrReplaceTileSql, tile.Coordinate);

            command.Parameters.AddWithValue("$content", tile.Content);
            command.Parameters.AddWithValue("$contentType", tile.ContentType ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("$entityTag", tile.EntityTag ?? (object)DBNull.Value);

            command.Parameters.AddWithValue(
                "$expiresDate",
                tile.ExpiresDate?.ToUnixTimeMilliseconds() ?? (object)DBNull.Value);

            await command.ExecuteNonQueryAsync(cancellationToken);

            return tile;
        }

        public async ValueTask<Tile> SelectTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            await using var connection = new SqliteConnection(this.connectionString);
            await OpenConnectionAsync(connection, cancellationToken);
            await using SqliteCommand command = CreateTileCommand(connection, SelectTileSql, tileCoordinate);
            await using SqliteDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

            return await reader.ReadAsync(cancellationToken)
                ? ReadTile(reader, tileCoordinate)
                : null;
        }

        public async ValueTask<Tile> DeleteTileAsync(
            Tile tile,
            CancellationToken cancellationToken = default)
        {
            await using var connection = new SqliteConnection(this.connectionString);
            await OpenConnectionAsync(connection, cancellationToken);
            await using SqliteCommand command = CreateTileCommand(connection, DeleteTileSql, tile.Coordinate);
            await command.ExecuteNonQueryAsync(cancellationToken);

            return tile;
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

        private SqliteCommand CreateTileCommand(
            SqliteConnection connection,
            string commandText,
            TileCoordinate tileCoordinate)
        {
            SqliteCommand command = connection.CreateCommand();
            command.CommandText = commandText;
            command.Parameters.AddWithValue("$source", this.source);
            command.Parameters.AddWithValue("$zoom", tileCoordinate.Zoom);
            command.Parameters.AddWithValue("$x", tileCoordinate.X);
            command.Parameters.AddWithValue("$y", tileCoordinate.Y);

            return command;
        }

        private static Tile ReadTile(SqliteDataReader reader, TileCoordinate tileCoordinate)
        {
            return new Tile
            {
                Coordinate = tileCoordinate,
                Content = reader.GetFieldValue<byte[]>(0),
                ContentType = reader.IsDBNull(1) ? null : reader.GetString(1),
                EntityTag = reader.IsDBNull(2) ? null : reader.GetString(2),

                ExpiresDate = reader.IsDBNull(3)
                    ? null
                    : DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(3))
            };
        }
    }
}

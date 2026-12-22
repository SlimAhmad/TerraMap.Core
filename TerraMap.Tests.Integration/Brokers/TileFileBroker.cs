// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Data.Sqlite;
using SkiaSharp;

namespace TerraMap.Tests.Integration.Brokers
{
    /// <summary>
    /// Writes a small MBTiles file, so that the tests need no map data from the internet.
    /// Every tile has one color that depends on its position.
    /// </summary>
    internal static class TileFileBroker
    {
        public const int MaximumZoom = 3;

        public static SKColor GetTileColor(int zoom, long x, long y) =>
            new SKColor(red: (byte)(40 + (zoom * 50)), green: (byte)(30 + (x * 25)), blue: (byte)(30 + (y * 25)));

        public static void CreateTileFile(string filePath)
        {
            using var connection = new SqliteConnection($"Data Source={filePath};Pooling=False");
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();

            Execute(
                connection,
                "CREATE TABLE metadata (name TEXT, value TEXT);" +
                "CREATE TABLE tiles (zoom_level INTEGER, tile_column INTEGER, tile_row INTEGER, tile_data BLOB);" +
                "INSERT INTO metadata VALUES ('name', 'tiles'), ('format', 'png'), ('minzoom', '0'), " +
                $"('maxzoom', '{MaximumZoom}'), ('bounds', '-180,-85.05,180,85.05'), ('type', 'baselayer');");

            for (int zoom = 0; zoom <= MaximumZoom; zoom++)
            {
                InsertTiles(connection, zoom);
            }

            transaction.Commit();
        }

        private static void InsertTiles(SqliteConnection connection, int zoom)
        {
            int tileCount = 1 << zoom;

            for (int x = 0; x < tileCount; x++)
            {
                for (int y = 0; y < tileCount; y++)
                {
                    // MBTiles counts rows from the south.
                    Execute(
                        connection,
                        "INSERT INTO tiles VALUES ($zoom, $column, $row, $content)",
                        ("$zoom", zoom),
                        ("$column", x),
                        ("$row", tileCount - 1 - y),
                        ("$content", CreateContent(GetTileColor(zoom, x, y))));
                }
            }
        }

        private static byte[] CreateContent(SKColor color)
        {
            using var bitmap = new SKBitmap(width: 256, height: 256);
            bitmap.Erase(color);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return content.ToArray();
        }

        private static void Execute(
            SqliteConnection connection,
            string commandText,
            params (string Name, object Value)[] parameters)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = commandText;

            foreach ((string name, object value) in parameters)
            {
                command.Parameters.AddWithValue(name, value);
            }

            command.ExecuteNonQuery();
        }
    }
}

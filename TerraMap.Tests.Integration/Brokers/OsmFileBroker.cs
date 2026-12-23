// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace TerraMap.Tests.Integration.Brokers
{
    /// <summary>
    /// Writes a small made-up town in OpenStreetMap's PBF format, so that the tests need no map
    /// data from the internet. Its streets form a grid of blocks.
    /// </summary>
    internal static class OsmFileBroker
    {
        public const string TownName = "Terraville";
        public const string MuseumName = "Museum of Maps";
        public const string MuseumHouseNumber = "12";
        public const int LowBridgeStreetRow = 5;
        private const int StreetCount = 6;
        private const double BlockSize = 0.002;
        private const double South = 10;
        private const double West = 10;
        private const long TownNodeId = 1000;
        private const long MuseumNodeId = 1001;

        public static double GetLatitude(double row) =>
            Math.Round(South + (row * BlockSize), digits: 7);

        public static double GetLongitude(double column) =>
            Math.Round(West + (column * BlockSize), digits: 7);

        public static string GetStreetName(int row) => $"Palm Street {row + 1}";

        public static string GetAvenueName(int column) => $"River Avenue {column + 1}";

        // The format is described at https://wiki.openstreetmap.org/wiki/PBF_Format.
        public static void CreateOsmFile(string filePath)
        {
            using FileStream fileStream = File.Create(filePath);
            var strings = new List<string> { string.Empty };
            byte[] nodes = CreateNodes(strings);
            byte[] ways = CreateWays(strings);
            byte[] stringTable = Join(strings.Select(text => CreateField(1, Encoding.UTF8.GetBytes(text))));

            WriteBlock(
                fileStream,
                type: "OSMHeader",
                CreateField(4, Encoding.UTF8.GetBytes("OsmSchema-V0.6")));

            WriteBlock(
                fileStream,
                type: "OSMData",
                Join([CreateField(1, stringTable), CreateField(2, nodes), CreateField(2, ways)]));
        }

        private static byte[] CreateNodes(List<string> strings)
        {
            IEnumerable<byte[]> crossings =
                from row in Enumerable.Range(0, StreetCount)
                from column in Enumerable.Range(0, StreetCount)
                select CreateNode(strings, GetCrossingId(row, column), row, column);

            byte[] town = CreateNode(
                strings,
                TownNodeId,
                row: 2.5,
                column: 2.5,
                ("place", "city"),
                ("name", TownName),
                ("population", "200000"));

            byte[] museum = CreateNode(
                strings,
                MuseumNodeId,
                row: 2.1,
                column: 3.5,
                ("tourism", "museum"),
                ("name", MuseumName),
                ("addr:housenumber", MuseumHouseNumber),
                ("addr:street", GetStreetName(row: 2)),
                ("addr:city", TownName),
                ("addr:postcode", "740001"));

            return Join(crossings.Append(town).Append(museum).Select(node => CreateField(1, node)));
        }

        private static byte[] CreateWays(List<string> strings)
        {
            int[] indexes = Enumerable.Range(0, StreetCount).ToArray();

            // High enough for every car, but not for most trucks.
            (string Key, string Value)[] lowBridgeTags = [("maxheight", "3"), ("maxweight", "10")];

            IEnumerable<byte[]> streets = indexes.Select(row =>
                CreateWay(
                    strings,
                    1 + row,
                    GetStreetName(row),
                    indexes.Select(column => GetCrossingId(row, column)),
                    row is LowBridgeStreetRow ? lowBridgeTags : []));

            IEnumerable<byte[]> avenues = indexes.Select(column =>
                CreateWay(
                    strings,
                    101 + column,
                    GetAvenueName(column),
                    indexes.Select(row => GetCrossingId(row, column))));

            return Join(streets.Concat(avenues).Select(way => CreateField(3, way)));
        }

        private static long GetCrossingId(int row, int column) =>
            1 + (row * StreetCount) + column;

        private static byte[] CreateNode(
            List<string> strings,
            long id,
            double row,
            double column,
            params (string Key, string Value)[] tags)
        {
            return Join(
            [
                CreateField(1, ZigZag(id)),
                CreateTags(strings, tags),
                CreateField(8, ZigZag(ToPosition(GetLatitude(row)))),
                CreateField(9, ZigZag(ToPosition(GetLongitude(column))))
            ]);
        }

        private static byte[] CreateWay(
            List<string> strings,
            long id,
            string name,
            IEnumerable<long> nodeIds,
            params (string Key, string Value)[] tags)
        {
            long previousId = 0;
            var differences = new List<byte[]>();

            foreach (long nodeId in nodeIds)
            {
                differences.Add(CreateNumber(ZigZag(nodeId - previousId)));
                previousId = nodeId;
            }

            return Join(
            [
                CreateField(1, (ulong)id),
                CreateTags(strings, [("highway", "residential"), ("name", name), .. tags]),
                CreateField(8, Join(differences))
            ]);
        }

        private static byte[] CreateTags(List<string> strings, params (string Key, string Value)[] tags)
        {
            return Join(
            [
                CreateField(2, Join(tags.Select(tag => CreateNumber(GetStringIndex(strings, tag.Key))))),
                CreateField(3, Join(tags.Select(tag => CreateNumber(GetStringIndex(strings, tag.Value)))))
            ]);
        }

        private static ulong GetStringIndex(List<string> strings, string text)
        {
            if (strings.Contains(text) is false)
            {
                strings.Add(text);
            }

            return (ulong)strings.IndexOf(text);
        }

        private static void WriteBlock(Stream stream, string type, byte[] content)
        {
            byte[] blob = Join([CreateField(2, (ulong)content.Length), CreateField(3, Compress(content))]);
            byte[] header = Join([CreateField(1, Encoding.UTF8.GetBytes(type)), CreateField(3, (ulong)blob.Length)]);
            var headerLength = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(headerLength, header.Length);
            stream.Write(Join([headerLength, header, blob]));
        }

        private static byte[] Compress(byte[] content)
        {
            using var memoryStream = new MemoryStream();

            using (var zLibStream = new ZLibStream(memoryStream, CompressionLevel.Optimal))
            {
                zLibStream.Write(content);
            }

            return memoryStream.ToArray();
        }

        // The format counts in ten-millionths of a degree.
        private static long ToPosition(double degrees) =>
            (long)Math.Round(degrees * 10_000_000);

        private static ulong ZigZag(long number) =>
            (ulong)((number << 1) ^ (number >> 63));

        private static byte[] CreateField(int fieldNumber, ulong number) =>
            Join([CreateNumber((ulong)(fieldNumber << 3)), CreateNumber(number)]);

        private static byte[] CreateField(int fieldNumber, byte[] content) =>
            Join([CreateNumber((ulong)((fieldNumber << 3) | 2)), CreateNumber((ulong)content.Length), content]);

        private static byte[] CreateNumber(ulong number)
        {
            var bytes = new List<byte>();

            while (number > 127)
            {
                bytes.Add((byte)(number | 128));
                number >>= 7;
            }

            bytes.Add((byte)number);

            return [.. bytes];
        }

        private static byte[] Join(IEnumerable<byte[]> parts) =>
            parts.SelectMany(part => part).ToArray();
    }
}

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

namespace TerraMap.Bindings.Mapbox.Android.Tests.Acceptance.AndroidPackages
{
    // Reads class names from Android apps (.dex files) and Java libraries (.class files).
    internal static class JavaClassReader
    {
        public static IEnumerable<string> ReadAppClasses(string appPath)
        {
            using ZipArchive app = ZipFile.OpenRead(appPath);

            return app.Entries.Where(entry => entry.FullName.EndsWith(".dex", StringComparison.Ordinal))
                .SelectMany(entry => ReadDexClasses(ReadBytes(entry)))
                    .ToList();
        }

        public static IEnumerable<string> ReadPlatformClasses(string platformPath)
        {
            using ZipArchive platform = ZipFile.OpenRead(platformPath);

            return platform.Entries.Where(entry => entry.FullName.EndsWith(".class", StringComparison.Ordinal))
                .Select(entry => entry.FullName[..^".class".Length])
                    .ToList();
        }

        public static IEnumerable<string> ReadReferencedClasses(string libraryPath)
        {
            using ZipArchive library = ZipFile.OpenRead(libraryPath);

            return ReadReferencedClasses(library).ToHashSet();
        }

        private static IEnumerable<string> ReadReferencedClasses(ZipArchive library)
        {
            foreach (ZipArchiveEntry entry in library.Entries)
            {
                if (entry.FullName.EndsWith(".class", StringComparison.Ordinal))
                {
                    foreach (string referencedClass in ReadConstantPoolClasses(ReadBytes(entry)))
                    {
                        yield return referencedClass;
                    }
                }
                else if (entry.FullName == "classes.jar" || entry.FullName.StartsWith("libs/", StringComparison.Ordinal)
                    && entry.FullName.EndsWith(".jar", StringComparison.Ordinal))
                {
                    using var nestedLibrary = new ZipArchive(new MemoryStream(ReadBytes(entry)));

                    foreach (string referencedClass in ReadReferencedClasses(nestedLibrary))
                    {
                        yield return referencedClass;
                    }
                }
            }
        }

        private static List<string> ReadDexClasses(byte[] dex)
        {
            int ReadInteger(int offset) => BinaryPrimitives.ReadInt32LittleEndian(dex.AsSpan(offset));

            int stringsOffset = ReadInteger(0x3C);
            int typesOffset = ReadInteger(0x44);
            int classCount = ReadInteger(0x60);
            int classesOffset = ReadInteger(0x64);
            var classes = new List<string>(classCount);

            for (int index = 0; index < classCount; index++)
            {
                int typeIndex = ReadInteger(classesOffset + (index * 32));
                int stringIndex = ReadInteger(typesOffset + (typeIndex * 4));
                int start = ReadInteger(stringsOffset + (stringIndex * 4));

                while ((dex[start] & 0x80) != 0)
                {
                    start++;
                }

                start++;
                int end = Array.IndexOf(dex, (byte)0, start);
                classes.Add(Encoding.UTF8.GetString(dex, start + 1, end - start - 2));
            }

            return classes;
        }

        private static IEnumerable<string> ReadConstantPoolClasses(byte[] javaClass)
        {
            int ReadShort(int offset) => BinaryPrimitives.ReadUInt16BigEndian(javaClass.AsSpan(offset));

            int constantCount = ReadShort(8);
            var texts = new Dictionary<int, string>();
            var classIndexes = new List<int>();
            int offset = 10;

            for (int index = 1; index < constantCount; index++)
            {
                byte tag = javaClass[offset];

                switch (tag)
                {
                    case 1:
                        int length = ReadShort(offset + 1);
                        texts[index] = Encoding.UTF8.GetString(javaClass, offset + 3, length);
                        offset += 3 + length;
                        break;

                    case 7:
                        classIndexes.Add(ReadShort(offset + 1));
                        offset += 3;
                        break;

                    case 8 or 16 or 19 or 20:
                        offset += 3;
                        break;

                    case 15:
                        offset += 4;
                        break;

                    case 5 or 6:
                        offset += 9;
                        index++;
                        break;

                    default:
                        offset += 5;
                        break;
                }
            }

            return classIndexes.Select(index => texts[index])
                .Select(GetElementClass)
                    .Where(name => name.Length > 1);
        }

        private static string GetElementClass(string name)
        {
            string elementName = name.TrimStart('[');

            return name.StartsWith('[') && elementName.StartsWith('L')
                ? elementName[1..^1]
                : elementName;
        }

        private static byte[] ReadBytes(ZipArchiveEntry entry)
        {
            using Stream entryStream = entry.Open();
            using var memoryStream = new MemoryStream();
            entryStream.CopyTo(memoryStream);

            return memoryStream.ToArray();
        }
    }
}

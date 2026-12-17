using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>Immutable Arena_MVP samples. A different layout must never run against this collision grid.</summary>
    public sealed class NavigationGrid
    {
        internal readonly int Width, Scale;
        internal readonly short[] Millimeters;
        internal readonly byte[] Flags;
        public ClosingPass[] Passes { get; }

        internal NavigationGrid(string directory)
        {
            using var file = File.OpenRead(Path.Combine(directory, "navigation.bin.gz"));
            using var reader = new BinaryReader(new GZipStream(file, CompressionMode.Decompress));
            if (reader.ReadInt32() != 0x314E4544) throw new InvalidDataException("NAV_VERSION");
            Scale = reader.ReadInt32();
            Width = reader.ReadInt32();
            var digest = SHA256.HashData(File.ReadAllBytes(Path.Combine(directory, "layout.json")));
            if (Scale != 4 || Width != 641 || !CryptographicOperations.FixedTimeEquals(reader.ReadBytes(32), digest))
                throw new InvalidDataException("NAV_LAYOUT_MISMATCH");
            int count = reader.ReadInt32();
            if (count != 2) throw new InvalidDataException("NAV_PASSES");
            Passes = new ClosingPass[count];
            for (int i = 0; i < count; i++)
                Passes[i] = new ClosingPass(new(reader.ReadSingle(), reader.ReadSingle()), new(reader.ReadSingle(), reader.ReadSingle()),
                    reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            Flags = new byte[Width * Width];
            Millimeters = new short[Flags.Length];
            for (int i = 0; i < Flags.Length; i++)
            {
                Flags[i] = reader.ReadByte();
                Millimeters[i] = reader.ReadInt16();
            }
        }

        internal int Cell(GroundPoint p)
        {
            int x = (int)MathF.Round(p.x * Scale) + Width / 2, z = (int)MathF.Round(p.z * Scale) + Width / 2;
            return x < 0 || x >= Width || z < 0 || z >= Width ? -1 : z * Width + x;
        }

        internal GroundPoint Position(int cell) => new((cell % Width - Width/2)/(float)Scale, (cell / Width - Width/2)/(float)Scale);
    }
}

#if !NET8_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

#pragma warning disable IDE0130
namespace System.Numerics
#pragma warning restore IDE0130
{

    internal static class Crc32Fallback
    {
        // CRC-32 transition table.
        // While this implementation is based on the Castagnoli CRC-32 polynomial (CRC-32C),
        // x32 + x28 + x27 + x26 + x25 + x23 + x22 + x20 + x19 + x18 + x14 + x13 + x11 + x10 + x9 + x8 + x6 + x0,
        // this version uses reflected bit ordering, so 0x1EDC6F41 becomes 0x82F63B78u.
        private static readonly uint[] s_crcTable = Crc32ReflectedTable.Generate(0x82F63B78u);


#if NET6_0_OR_GREATER
internal static uint Crc32C(uint crc, byte data)
{
    ref uint lookupTable = ref MemoryMarshal.GetArrayDataReference(s_crcTable);
    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ data)) ^ (crc >> 8);

    return crc;
}

internal static uint Crc32C(uint crc, ushort data)
{
    ref uint lookupTable = ref MemoryMarshal.GetArrayDataReference(s_crcTable);

    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ (byte)data)) ^ (crc >> 8);
    data >>= 8;
    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ data)) ^ (crc >> 8);

    return crc;
}

internal static uint Crc32C(uint crc, uint data)
{
    ref uint lookupTable = ref MemoryMarshal.GetArrayDataReference(s_crcTable);
    return Crc32CCore(ref lookupTable, crc, data);
}

[MethodImpl(MethodImplOptions.AggressiveInlining)]
private static uint Crc32CCore(ref uint lookupTable, uint crc, uint data)
{
    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ (byte)data)) ^ (crc >> 8);
    data >>= 8;
    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ (byte)data)) ^ (crc >> 8);
    data >>= 8;
    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ (byte)data)) ^ (crc >> 8);
    data >>= 8;
    crc = Unsafe.Add(ref lookupTable, (nint)(byte)(crc ^ data)) ^ (crc >> 8);

    return crc;
}
#else
        internal static uint Crc32C(uint crc, byte data)
            => s_crcTable[(byte)(crc ^ data)] ^ (crc >> 8);

        internal static uint Crc32C(uint crc, ushort data)
        {
            crc = s_crcTable[(byte)(crc ^ (byte)data)] ^ (crc >> 8);
            data >>= 8;
            crc = s_crcTable[(byte)(crc ^ data)] ^ (crc >> 8);

            return crc;
        }

        internal static uint Crc32C(uint crc, uint data)
            => Crc32CCore(crc, data);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint Crc32CCore(uint crc, uint data)
        {
            crc = s_crcTable[(byte)(crc ^ (byte)data)] ^ (crc >> 8);
            data >>= 8;
            crc = s_crcTable[(byte)(crc ^ (byte)data)] ^ (crc >> 8);
            data >>= 8;
            crc = s_crcTable[(byte)(crc ^ (byte)data)] ^ (crc >> 8);
            data >>= 8;
            crc = s_crcTable[(byte)(crc ^ data)] ^ (crc >> 8);

            return crc;
        }
#endif


        internal static class Crc32ReflectedTable
        {
            internal static uint[] Generate(uint reflectedPolynomial)
            {
                uint[] table = new uint[256];

                for (int i = 0; i < 256; i++)
                {
                    uint val = (uint)i;

                    for (int j = 0; j < 8; j++)
                    {
                        if ((val & 0b0000_0001) == 0)
                        {
                            val >>= 1;
                        }
                        else
                        {
                            val = (val >> 1) ^ reflectedPolynomial;
                        }
                    }

                    table[i] = val;
                }

                return table;
            }
        }
    }
}
#endif

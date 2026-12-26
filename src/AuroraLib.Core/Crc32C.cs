using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if NET6_0_OR_GREATER
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
#endif

namespace AuroraLib.Core
{
    /// <summary>
    /// Computes CRC-32C (Castagnoli) checksums.
    /// </summary>
    public static class Crc32C
    {
        /// <summary>
        /// Accumulates the CRC (Cyclic redundancy check) checksum.
        /// </summary>
        /// <param name="crc">The base value to calculate checksum on</param>
        /// <param name="data">The data for which to compute the checksum</param>
        /// <returns>The CRC-checksum</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Compute(uint crc, byte data)
#if NET6_0
        {
            if (Sse42.IsSupported)
                return Sse42.Crc32(crc, data);

            if (Crc32.IsSupported)
                return Crc32.ComputeCrc32C(crc, data);

            return Crc32Fallback.Crc32C(crc, data);
        }
#else
            => BitOperations.Crc32C(crc, data);
#endif

        /// <summary>
        /// Accumulates the CRC (Cyclic redundancy check) checksum.
        /// </summary>
        /// <param name="crc">The base value to calculate checksum on</param>
        /// <param name="data">The data for which to compute the checksum</param>
        /// <returns>The CRC-checksum</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Compute(uint crc, ushort data)
#if NET6_0
        {
            if (Sse42.IsSupported)
                return Sse42.Crc32(crc, data);

            if (Crc32.IsSupported)
                return Crc32.ComputeCrc32C(crc, data);

            return Crc32Fallback.Crc32C(crc, data);
        }
#else
            => BitOperations.Crc32C(crc, data);
#endif

        /// <summary>
        /// Accumulates the CRC (Cyclic redundancy check) checksum.
        /// </summary>
        /// <param name="crc">The base value to calculate checksum on</param>
        /// <param name="data">The data for which to compute the checksum</param>
        /// <returns>The CRC-checksum</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Compute(uint crc, uint data)
#if NET6_0
        {
            if (Sse42.IsSupported)
                return Sse42.Crc32(crc, data);

            if (Crc32.IsSupported)
                return Crc32.ComputeCrc32C(crc, data);

            return Crc32Fallback.Crc32C(crc, data);
        }
#else
            => BitOperations.Crc32C(crc, data);
#endif

        /// <summary>
        /// Accumulates the CRC (Cyclic redundancy check) checksum.
        /// </summary>
        /// <param name="crc">The base value to calculate checksum on</param>
        /// <param name="data">The data for which to compute the checksum</param>
        /// <returns>The CRC-checksum</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Compute(uint crc, ulong data)
#if NET6_0
        {
            if (Sse42.X64.IsSupported)
                return (uint)Sse42.X64.Crc32(crc, data);

            if (Crc32.Arm64.IsSupported)
                return Crc32.Arm64.ComputeCrc32C(crc, data);

            return Compute(Compute(crc, (uint)(data)), (uint)(data >> 32));
        }
#else
            => BitOperations.Crc32C(crc, data);
#endif

        /// <summary>
        /// Accumulates the CRC (Cyclic Redundancy Check) checksum.
        /// </summary>
        /// <param name="crc">The base value to calculate the checksum on.</param>
        /// <param name="data">The data for which to compute the checksum.</param>
        /// <returns>The accumulated CRC checksum.</returns>
        public static uint Compute(uint crc, ReadOnlySpan<byte> data)
        {
            if (data.Length >= 4)
            {
                var ints = MemoryMarshal.Cast<byte, uint>(data);
                foreach (var i in ints)
                    crc = Compute(crc, i);
                data = data.Slice(ints.Length * 4);
            }
            foreach (byte b in data)
                crc = Compute(crc, b);

            return crc;
        }

        /// <summary>
        /// Accumulates the CRC (Cyclic Redundancy Check) checksum.
        /// </summary>
        /// <param name="data">The data for which to compute the checksum.</param>
        /// <returns>The accumulated CRC checksum.</returns>
        public static uint Compute(ReadOnlySpan<byte> data)
        {
            uint crc = 0xFFFFFFFF;
            return ~Compute(crc, data);
        }

    }
}

using AuroraLib.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace CoreUnitTest
{
    [TestClass]
    public class Crc32CTests
    {
        [TestMethod]
        public void Compute_EmptyData_ReturnsZero()
        {
            Assert.AreEqual(0x00000000u, Crc32C.Compute(ReadOnlySpan<byte>.Empty));
        }

        [TestMethod]
        public void Compute_KnownTestVector_ReturnsExpectedChecksum()
        {
            byte[] data = System.Text.Encoding.ASCII.GetBytes("123456789");

            Assert.AreEqual(0xE3069283u, Crc32C.Compute(data));
        }

        [DataTestMethod]
        [DataRow((byte)0x31)]
        [DataRow((byte)0x00)]
        [DataRow((byte)0xFF)]
        public void Compute_Byte_ReturnsExpectedChecksum(byte data)
        {
            Assert.AreEqual(
                ~ReferenceCrc32C(new byte[] { data }),
                Crc32C.Compute(0xFFFFFFFF, data));
        }

        [DataTestMethod]
        [DataRow((ushort)0x3231)]
        [DataRow((ushort)0x0000)]
        [DataRow((ushort)0xFFFF)]
        public void Compute_UInt16_ReturnsExpectedChecksum(ushort data)
        {
            Assert.AreEqual(
                ~ReferenceCrc32C(BitConverter.GetBytes(data)),
                Crc32C.Compute(0xFFFFFFFF, data));
        }

        [DataTestMethod]
        [DataRow(0x34333231u)]
        [DataRow(0x00000000u)]
        [DataRow(0xFFFFFFFFu)]
        public void Compute_UInt32_ReturnsExpectedChecksum(uint data)
        {
            Assert.AreEqual(
                ~ReferenceCrc32C(BitConverter.GetBytes(data)),
                Crc32C.Compute(0xFFFFFFFF, data));
        }

        [DataTestMethod]
        [DataRow(0x3837363534333231ul)]
        [DataRow(0x0000000000000000ul)]
        [DataRow(0xFFFFFFFFFFFFFFFFul)]
        public void Compute_UInt64_ReturnsExpectedChecksum(ulong data)
        {
            Assert.AreEqual(
                ~ReferenceCrc32C(BitConverter.GetBytes(data)),
                Crc32C.Compute(0xFFFFFFFF, data));
        }

        [TestMethod]
        public void Compute_Incremental_MatchesSinglePass()
        {
            var random = new Random(12345);
            byte[] data = new byte[1024];
            random.NextBytes(data);

            uint crc = 0xFFFFFFFF;
            int offset = 0;

            while (offset < data.Length)
            {
                int count = Math.Min(7, data.Length - offset);
                crc = Crc32C.Compute(crc, data.AsSpan(offset, count));
                offset += count;
            }

            Assert.AreEqual(Crc32C.Compute(data), ~crc);
        }

        private static uint ReferenceCrc32C(ReadOnlySpan<byte> data)
        {
            uint crc = 0xFFFFFFFF;

            foreach (byte value in data)
            {
                crc ^= value;

                for (int i = 0; i < 8; i++)
                    crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0x82F63B78u : 0);
            }

            return ~crc;
        }
    }
}

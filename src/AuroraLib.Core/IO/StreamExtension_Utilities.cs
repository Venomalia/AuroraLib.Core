using AuroraLib.Core;
using AuroraLib.Core.Exceptions;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace AuroraLib.Core.IO
{
    /// <summary>
    /// Extension of the <see cref="Stream"/>.
    /// </summary>
    public static partial class StreamExtension
    {

        #region For
        /// <summary>
        /// Invokes <paramref name="func"/> of <typeparamref name="T"/> for <paramref name="count"/> times within this <typeparamref name="S"/>/>.
        /// </summary>
        /// <typeparam name="T">The value returned by <paramref name="func"/>.</typeparam>
        /// <typeparam name="S"></typeparam>
        /// <param name="stream"></param>
        /// <param name="count">How many times the <paramref name="func"/> should be Invoke</param>
        /// <param name="func">a function to be called <paramref name="count"/> times x</param>
        /// <returns></returns>
        [DebuggerStepThrough]
        public static T[] For<T, S>(this S stream, int count, Func<S, T> func) where S : Stream
        {
            T[] values = new T[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = func(stream);
            }
            return values;
        }

        #endregion

        #region At
        /// <summary>
        /// Invokes <paramref name="func"/> at the given <paramref name="offset"/> and <paramref name="origin"/> within the <typeparamref name="S"/>, retains the current position within the <typeparamref name="S"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="S"></typeparam>
        /// <param name="stream"></param>
        /// <param name="offset">A byte offset relative to the origin parameter.</param>
        /// <param name="origin">A value of type SeekOrigin indicating the reference point used to obtain the new position.</param>
        /// <param name="func">a function to be Invoke at the desired position</param>
        /// <returns>The value <typeparamref name="T"/> returned by <paramref name="func"/>.</returns>
        /// <exception cref="IOException">An I/O error occurred, or Another thread may have caused an unexpected change in the position of the operating system's file handle</exception>
        /// <exception cref="ObjectDisposedException">The stream is closed</exception>
        /// <exception cref="NotSupportedException">The current stream instance does not support writing</exception>
        [DebuggerStepThrough]
        public static T At<T, S>(this S stream, long offset, SeekOrigin origin, Func<S, T> func) where S : Stream
        {
            long orpos = stream.Position;
            stream.Seek(offset, origin);
            try
            {
                return func(stream);
            }
            finally
            {
                stream.Seek(orpos, SeekOrigin.Begin);
            }
        }

        /// <summary>
        /// Invokes <paramref name="func"/> at the given <paramref name="offset"/> and <paramref name="origin"/> within the <typeparamref name="S"/>, retains the current position within the <typeparamref name="S"/>.
        /// </summary>
        /// <typeparam name="S"></typeparam>
        /// <param name="stream"></param>
        /// <param name="offset">A byte offset relative to the origin parameter.</param>
        /// <param name="origin">A value of type SeekOrigin indicating the reference point used to obtain the new position.</param>
        /// <param name="func">a function to be Invoke at the desired position</param>
        /// <exception cref="IOException">An I/O error occurred, or Another thread may have caused an unexpected change in the position of the operating system's file handle</exception>
        /// <exception cref="ObjectDisposedException">The stream is closed</exception>
        /// <exception cref="NotSupportedException">The current stream instance does not support writing</exception>
        [DebuggerStepThrough]
        public static void At<S>(this S stream, long offset, SeekOrigin origin, Action<S> func) where S : Stream
        {
            long orpos = stream.Position;
            stream.Seek(offset, origin);
            try
            {
                func(stream);
            }
            finally
            {
                stream.Seek(orpos, SeekOrigin.Begin);
            }
        }

        /// <summary>
        /// Invokes <paramref name="func"/> at the given <paramref name="position"/> within the <typeparamref name="S"/>, retains the current position within the <typeparamref name="S"/>.
        /// </summary>
        /// <typeparam name="T">The value returned by <paramref name="func"/>.</typeparam>
        /// <typeparam name="S"></typeparam>
        /// <param name="stream"></param>
        /// <param name="position">the position within the current</param>
        /// <param name="func">a function to be Invoke at the desired position</param>
        /// <returns>The value <typeparamref name="T"/> returned by <paramref name="func"/>.</returns>
        /// <exception cref="IOException">An I/O error occurred, or Another thread may have caused an unexpected change in the position of the operating system's file handle</exception>
        /// <exception cref="ObjectDisposedException">The stream is closed</exception>
        /// <exception cref="NotSupportedException">The current stream instance does not support writing</exception>
        [DebuggerStepThrough]
        public static T At<T, S>(this S stream, long position, Func<S, T> func) where S : Stream
            => stream.At(position, SeekOrigin.Begin, func);

        /// <summary>
        /// Invokes <paramref name="func"/> at the given <paramref name="position"/> within the <typeparamref name="S"/>, retains the current position within the <typeparamref name="S"/>.
        /// </summary>
        /// <typeparam name="S"></typeparam>
        /// <param name="stream"></param>
        /// <param name="position">the position within the current</param>
        /// <param name="func">a function to be Invoke at the desired position</param>
        /// <exception cref="IOException">An I/O error occurred, or Another thread may have caused an unexpected change in the position of the operating system's file handle</exception>
        /// <exception cref="ObjectDisposedException">The stream is closed</exception>
        /// <exception cref="NotSupportedException">The current stream instance does not support writing</exception>
        [DebuggerStepThrough]
        public static void At<S>(this S stream, long position, Action<S> func) where S : Stream
            => stream.At(position, SeekOrigin.Begin, func);
        #endregion

        #region Peek
        /// <summary>
        /// Returns the result of the given function on the specified <paramref name="stream"/> without changing the stream position.
        /// </summary>
        /// <typeparam name="T">The type of the value returned by the function.</typeparam>
        /// <typeparam name="S">The type of the stream.</typeparam>
        /// <param name="stream">The stream to peek at.</param>
        /// <param name="func">The function to apply to the stream.</param>
        /// <returns>The result of the given function.</returns>
        [DebuggerStepThrough]
        public static T Peek<T, S>(this S stream, Func<S, T> func) where S : Stream
        {
            long orpos = stream.Position;
            try
            {
                return func(stream);
            }
            finally
            {
                stream.Seek(orpos, SeekOrigin.Begin);
            }
        }

        /// <summary>
        /// Reads a value of type <typeparamref name="T"/> from the given <paramref name="stream"/> without advancing its position.
        /// </summary>
        /// <typeparam name="T">The type of the value to read.</typeparam>
        /// <param name="stream">The stream to read from.</param>
        /// <returns>The value of type T read from the stream.</returns>
        /// <exception cref="EndOfStreamException">Thrown when attempting to read <typeparamref name="T"/> beyond the end of the stream.</exception>
        /// <exception cref="NotSupportedException">The stream does not support reading.</exception>
        /// <exception cref="IOException">An I/O error occurred.</exception>
        /// <exception cref="ObjectDisposedException">Methods were called after the stream was closed.</exception>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe T Peek<T>(this Stream stream) where T : unmanaged
        {
            try
            {
                return stream.Read<T>();
            }
            finally
            {
                stream.Position -= sizeof(T);
            }
        }
        #endregion

        #region PeekByte
        /// <summary>
        /// Peek the next byte
        /// </summary>
        /// <param name="stream">this</param>
        /// <returns>The next byte to be read</returns>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte PeekByte(this Stream stream)
        {
            byte val = stream.ReadUInt8();
            stream.Position--;
            return val;
        }
        #endregion

        #region ToArray
        /// <summary>
        /// Writes the stream contents to a byte array, regardless of the <see cref="Stream.Position"/>.
        /// </summary>
        /// <param name="stream">The stream to convert.</param>
        /// <returns>A array containing the content of the stream.</returns>
        [DebuggerStepThrough]
        public static byte[] ToArray(this Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
#if NET6_0_OR_GREATER
            byte[] copy = GC.AllocateUninitializedArray<byte>(checked((int)stream.Length));
            stream.ReadExactly(copy);
#else
            byte[] copy = new byte[checked((int)stream.Length)];
            stream.ReadExactly(copy, 0, copy.Length);
#endif
            return copy;
        }
        #endregion

        #region Match
        /// <summary>
        /// Matches the specified <paramref name="expected"/> identifier with the data in the <paramref name="stream"/>.
        /// </summary>
        /// <param name="stream">The stream to match against.</param>
        /// <param name="expected">The expected bytes to match.</param>
        /// <returns>true if the specified bytes match the data in the stream; otherwise, false.</returns>
        [DebuggerStepThrough]
        public static bool Match(this Stream stream, ReadOnlySpan<byte> expected)
        {
            Span<byte> buffer = stackalloc byte[expected.Length];
            int i = stream.Read(buffer);
            return i == expected.Length && buffer.SequenceEqual(expected);
        }

        /// <summary>
        /// Matches the identifier in the <paramref name="stream"/> with the specified <paramref name="expected"/> identifier and throws an <see cref="InvalidIdentifierException"/> if the match fails.
        /// </summary>
        /// <param name="stream">The stream to match against.</param>
        /// <param name="expected">The expected bytes to match.</param>
        /// <exception cref="InvalidIdentifierException">Thrown when the match fails.</exception>
        [DebuggerStepThrough]
        public static void MatchThrow(this Stream stream, ReadOnlySpan<byte> expected)
        {
            Span<byte> buffer = stackalloc byte[expected.Length];
            int bytesRead = stream.Read(buffer);

            if (bytesRead != expected.Length)
                throw new EndOfStreamException($"Expected {expected.Length} bytes but only {bytesRead} were available.");

            if (!buffer.SequenceEqual(expected))
                throw new InvalidIdentifierException(buffer, expected);
        }

        #endregion

        #region Search

        /// <summary>
        /// Searches for a specific pattern in a stream and moves its position until the pattern is found.
        /// Moves the current position until a pattern is found or the end is reached.
        /// </summary>
        /// <param name="stream">The stream to search.</param>
        /// <param name="pattern">The pattern to search for.</param>
        /// <returns>True if the pattern is found in the stream, otherwise false.</returns>
        [DebuggerStepThrough]
        public static bool Search(this Stream stream, ReadOnlySpan<byte> pattern)
        {
            int i = 0;
            int readbyte;
            while ((readbyte = stream.ReadByte()) > -1)
            {
                if (readbyte == pattern[i])
                {
                    i++;
                    if (i != pattern.Length)
                        continue;

                    stream.Seek(-pattern.Length, SeekOrigin.Current);
                    return true;
                }
                else
                {
                    i = 0;
                }
            }
            return false;
        }

        /// <inheritdoc cref="Search(Stream, ReadOnlySpan{byte})"/>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Search(this Stream stream, string pattern) => stream.Search(DefaultEncoding.GetBytes(pattern));

        /// <inheritdoc cref="Search(Stream, ReadOnlySpan{byte})"/>
        /// <param name="stream">The stream to search.</param>
        /// <param name="patterns">The patterns of bytes to search for.</param>
        /// <param name="match">When this method returns true, contains the matched pattern; otherwise, null.</param>
        public static bool Search(this Stream stream, IEnumerable<byte[]> patterns, out byte[] match)
        {
            int[] i = new int[patterns.Count()];
            for (int p = 0; p < patterns.Count(); p++)
                i[p] = 0;

            int readbyte;
            while ((readbyte = stream.ReadByte()) > -1)
            {
                for (int p = 0; p < patterns.Count(); p++)
                {
                    if (readbyte == patterns.ElementAt(p)[i[p]])
                    {
                        i[p]++;
                        if (i[p] != patterns.ElementAt(p).Length)
                            continue;

                        stream.Seek(-patterns.ElementAt(p).Length, SeekOrigin.Current);
                        match = patterns.ElementAt(p);
                        return true;
                    }
                    else
                        i[p] = 0;
                }
            }
            match = Array.Empty<byte>();
            return false;
        }
        #endregion

        #region DetectByteOrder
        /// <summary>
        /// Detects the byte order (Endianess) of a data stream based on the smallest possible value.
        /// </summary>
        /// <typeparam name="T">The type of the values in the stream..</typeparam>
        /// <param name="stream">The stream containing the data.</param>
        /// <param name="count">The number of items.</param>
        /// <returns>The detected byte order.</returns>
        [DebuggerStepThrough]
        public static unsafe Endian DetectByteOrder<T>(this Stream stream, int count = 1) where T : unmanaged, IComparable<T>
        {
            long orpos = stream.Position;
            int trend = 0;
            for (int i = 0; i < count; i++)
            {
                T valueLE = stream.Read<T>();
                T valueBE = ReverseEndianness(valueLE);
                trend += valueLE.CompareTo(valueBE);
            }
            stream.Seek(orpos, SeekOrigin.Begin);
            return trend < 0 ? Endian.Little : Endian.Big;

            static T ReverseEndianness(T value)
            {
                value.AsBytes().Reverse();
                return value;
            }
        }

        /// <summary>
        /// Detects the byte order (Endianess) of a data stream based on the proximity to a reference value.
        /// </summary>
        /// <typeparam name="T">The type of the values in the stream..</typeparam>
        /// <param name="stream">The stream containing the data.</param>
        /// <param name="reference">The reference value used to determine proximity.</param>
        /// <returns>The detected byte order.</returns>
        [DebuggerStepThrough]
        public static unsafe Endian DetectByteOrderByDistance<T>(this Stream stream, T reference) where T : unmanaged, IConvertible
        {
            T valueLE = stream.Peek<T>();
            T valueBE = ReverseEndianness(valueLE);

            double dRef = reference.ToDouble(null);
            double diff1 = Math.Abs(valueLE.ToDouble(null) - dRef);
            double diff2 = Math.Abs(valueBE.ToDouble(null) - dRef);

            return diff1 < diff2 ? Endian.Little : Endian.Big;

            static T ReverseEndianness(T value)
            {
                value.AsBytes().Reverse();
                return value;
            }
        }
        #endregion

        #region Skip
        /// <summary>
        /// Skips a specified number of bytes in the stream.
        /// </summary>
        /// <param name="stream">The stream to skip bytes from.</param>
        /// <param name="count">The number of bytes to skip.</param>
        [DebuggerStepThrough]
        public static void Skip(this Stream stream, int count)
        {
            if (count < 1)
                return;

            if (stream.CanSeek)
            {
                stream.Seek(count, SeekOrigin.Current);
            }
            else
            {
#if NET5_0_OR_GREATER
                if (count > 2048)
                {
#endif
                byte[] sharedBuffer = ArrayPool<byte>.Shared.Rent(count);
                try
                {
                    stream.ReadExactly(sharedBuffer, 0, count);
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(sharedBuffer);
                }
#if NET5_0_OR_GREATER
                }
                else
                {
                    stream.ReadExactly(stackalloc byte[count]);
                }
#endif
            }
        }
        #endregion

        #region Align

        /// <summary>
        /// Align the position within the current stream to the nearest possible boundary.
        /// </summary>
        /// <param name="stream">the current stream</param>
        /// <param name="offset">A byte offset relative to the origin parameter.</param>
        /// <param name="origin">A value of type <see cref="SeekOrigin"/> indicating the reference point used to obtain the new position.</param>
        /// <param name="boundary">The byte boundary to Seek to.</param>
        /// <returns>The new position within the current stream.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when boundary is less than or equal to 0 or not a power of 2.</exception>
        [DebuggerStepThrough]
        public static long Align(this Stream stream, long offset, SeekOrigin origin, int boundary = 32)
        {
            offset = origin switch
            {
                SeekOrigin.Begin => offset,
                SeekOrigin.Current => offset + stream.Position,
                SeekOrigin.End => stream.Length - offset,
                _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, ThrowIf.InvalidEnumMessage(origin, nameof(origin)))
            };

            return stream.Seek(AlignPosition(offset, boundary), SeekOrigin.Begin);
        }

        /// <inheritdoc cref="Align(Stream, long, SeekOrigin, int)"/>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Align(this Stream stream, int boundary = 32)
            => stream.Seek(AlignPosition(stream.Position, boundary), SeekOrigin.Begin);

        #endregion

        #region WritePadding

        /// <summary>
        /// Writes the specified padding byte until the requested number of bytes has been written.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="count">The total number of padding bytes to write.</param>
        /// <param name="padding">The padding byte (default is 0x00).</param>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WritePadding(this Stream stream, int count, byte padding = 0x00)
        {
            if (count == 0)
                return;

            Span<byte> buffer = stackalloc byte[Math.Min(count, 0x100)];
            buffer.Fill(padding);
            stream.WritePadding(count, buffer);
        }

        /// <summary>
        /// Writes the specified padding pattern repeatedly until the requested number of bytes has been written.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="count">The total number of padding bytes to write.</param>
        /// <param name="padding">The padding pattern to repeat.</param>
        [DebuggerStepThrough]
        public static void WritePadding(this Stream stream, int count, ReadOnlySpan<byte> padding)
        {
            if (count == 0)
                return;

            if (padding.IsEmpty)
                throw new ArgumentException("Padding pattern cannot be empty.", nameof(padding));

            while (count > 0)
            {
                int length = Math.Min(count, padding.Length);
                stream.Write(padding.Slice(0, length));
                count -= length;
            }
        }

        #endregion

        #region WriteAlign

        /// <summary>
        /// Writes padding bytes to the stream until its position aligns with the specified boundary.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="boundary">The boundary to align the position of the stream with.</param>
        /// <param name="padding">The byte value to use for padding (default is 0x00).</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when boundary is less than or equal to 0 or not a power of 2.</exception>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteAlign(this Stream stream, int boundary = 32, byte padding = 0x00)
        {
            int remainder = GetAlignmentRemainder(stream.Position, boundary);
            if (remainder == 0)
                return;

            stream.WritePadding(boundary - remainder, padding);
        }

        /// <summary>
        /// Writes <paramref name="padding"/> to the <paramref name="stream"/> to align the position to the specified <paramref name="boundary"/>.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="boundary">The desired alignment boundary.</param>
        /// <param name="padding">The padding characters to write.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when boundary is less than or equal to 0 or not a power of 2.</exception>
        [DebuggerStepThrough]
        public static void WriteAlign(this Stream stream, int boundary, ReadOnlySpan<byte> padding)
        {
            int remainder = GetAlignmentRemainder(stream.Position, boundary);
            if (remainder == 0)
                return;

            stream.WritePadding(boundary - remainder, padding);
        }

        #endregion

        /// <summary>
        /// Calculates the aligned position based on the specified <paramref name="position"/> and <paramref name="boundary"/>.
        /// </summary>
        /// <param name="position">The position to align.</param>
        /// <param name="boundary">The alignment boundary (default is 32).</param>
        /// <returns>The aligned position.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when boundary is less than or equal to 0 or not a power of 2.</exception>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long AlignPosition(long position, int boundary = 32)
        {
            int remainder = GetAlignmentRemainder(position, boundary);
            return remainder == 0 ? position : position + boundary - remainder;
        }

        private static int GetAlignmentRemainder(long position, int boundary)
        {
            if (boundary <= 0)
                throw new ArgumentOutOfRangeException(nameof(boundary), "Boundary must be greater than zero.");
            if ((boundary & (boundary - 1)) != 0)
                throw new ArgumentOutOfRangeException(nameof(boundary), "Boundary must be a power of 2.");

            return (int)(position & (boundary - 1));
        }
    }
}

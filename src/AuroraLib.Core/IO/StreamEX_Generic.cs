using AuroraLib.Core.Collections;
using AuroraLib.Core.Exceptions;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AuroraLib.Core.IO
{
    public static partial class StreamEx
    {
        /// <summary>
        /// Specifies the system's byte order as either <see cref="Endian.Little"/> or <see cref="Endian.Big"/>.
        /// </summary>
#if BIGENDIAN
        public const Endian SystemOrder = Endian.Big;
#else
        public const Endian SystemOrder = Endian.Little;
#endif

        #region Read
        /// <summary>
        /// Reads a unmanaged struct of <typeparamref name="T"/> from the <see cref="Stream"/>.
        /// </summary>
        /// <typeparam name="T">The type of element.</typeparam>
        /// <param name="stream">The stream to read from.</param>
        /// <returns>The value <typeparamref name="T"/> that were read.</returns>
        /// <inheritdoc cref="ThrowHelper.EndOfStreamException{T}()"/>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe T Read<T>(this Stream stream) where T : unmanaged
        {
            T value;
            Span<byte> buffer = new Span<byte>(&value, sizeof(T));

            if (stream.Read(buffer) != buffer.Length)
                ThrowHelper.EndOfStreamException<T>();

            return value;
        }

        /// <summary>
        /// Reads a span of <typeparamref name="T"/> from the <see cref="Stream"/>.
        /// </summary>
        /// <typeparam name="T">The type of the values in the span.</typeparam>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="values">The span of values to read into.</param>
        /// <inheritdoc cref="ThrowHelper.EndOfStreamException{T}()"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe static void Read<T>(this Stream stream, Span<T> values) where T : unmanaged
        {
            Span<byte> buffer = MemoryMarshal.Cast<T, byte>(values);

            if (stream.Read(buffer) != buffer.Length)
                ThrowHelper.EndOfStreamException<T>(values.Length);
        }
        #endregion

        #region Write
        /// <summary>
        /// Writes the specified Value of <typeparamref name="T"/> to the <see cref="Stream"/>.
        /// </summary>
        /// <typeparam name="T">The type of the value to write.</typeparam>
        /// <param name="stream">The stream to write the value to.</param>
        /// <param name="value">The value to write to the stream.</param>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Write<T>(this Stream stream, T value) where T : unmanaged
        {
            Span<byte> buffer = new Span<byte>(&value, sizeof(T));
            stream.Write(buffer);
        }

        /// <summary>
        /// Writes the data from the specified <see cref="ReadOnlySpan{T}"/> to the <see cref="Stream"/>.
        /// </summary>
        /// <typeparam name="T">The type of elements in the span.</typeparam>
        /// <param name="stream">The stream to write the data to.</param>
        /// <param name="span">The ReadOnlySpan containing the data to write.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Write<T>(this Stream stream, ReadOnlySpan<T> span) where T : unmanaged
        {
            ReadOnlySpan<byte> buffer = MemoryMarshal.Cast<T, byte>(span);
            stream.Write(buffer);
        }

        /// <summary>
        /// Writes multiple instances of the specified <typeparamref name="T"/> <paramref name="objekt"/> to the <see cref="Stream"/>.
        /// </summary>
        /// <typeparam name="T">The type of the object to write.</typeparam>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="objekt">The object to write.</param>
        /// <param name="count">The number of times to write the object.</param>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Write<T>(this Stream stream, T objekt, uint count) where T : unmanaged
        {
            Span<byte> buffer = new Span<byte>(&objekt, sizeof(T));
            for (int i = 0; i < count; i++)
            {
                stream.Write(buffer);
            }
        }

        /// <inheritdoc cref="Write{T}(Stream, T, uint)"/>
        public static unsafe void Write<T>(this Stream stream, T objekt, int count) where T : unmanaged
            => Write(stream, objekt, (uint)count);

        #endregion

        #region Read&Write Collection
        /// <summary>
        /// Reads a collection of type <typeparamref name="T"/> from the provided <paramref name="stream"/> into the specified <paramref name="Collection"/>.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="stream">The stream to read data from.</param>
        /// <param name="Collection">The collection to populate with the read data.</param>
        /// <param name="count">The number of elements to read from the stream.</param>
        public static void ReadCollection<T>(this Stream stream, ICollection<T> Collection, int count) where T : unmanaged
        {
            ThrowIf.Null(Collection, nameof(Collection));
            ThrowIf.Negative(count, nameof(count));
            ThrowIf.ReadOnly(Collection.IsReadOnly, nameof(Collection));

            int sizeInb = count * Unsafe.SizeOf<T>();

            if (sizeInb < 0x300)
            {
                Span<T> data = stackalloc T[count];
                stream.Read(data);
                Collection.AddRange(data);
                return;
            }

            byte[] buffer = ArrayPool<byte>.Shared.Rent(sizeInb);
            try
            {
                stream.ReadExactly(buffer, 0, sizeInb);
                Span<T> bSpan = MemoryMarshal.Cast<byte, T>(buffer.AsSpan(0, sizeInb));
                Collection.AddRange(bSpan);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        /// <summary>
        /// Writes a <paramref name="Collection"/> of type <typeparamref name="T"/> to the provided <paramref name="stream"/>.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="stream">The stream to write data to.</param>
        /// <param name="Collection">The collection containing the data to be written.</param>
        public static void WriteCollection<T>(this Stream stream, ICollection<T> Collection) where T : unmanaged
        {
            ThrowIf.Null(Collection, nameof(Collection));

            if (Collection is List<T> list)
            {
                Write(stream, (ReadOnlySpan<T>)list.UnsafeAsSpan());
                return;
            }
            else if (Collection is PoolList<T> pool)
            {
                Write(stream, (ReadOnlySpan<T>)pool.UnsafeAsSpan());
                return;
            }
            else if (Collection is T[] array)
            {
                Write(stream, (ReadOnlySpan<T>)array);
                return;
            }

            T[] copy = ArrayPool<T>.Shared.Rent(Collection.Count);
            try
            {
                Collection.CopyTo(copy, 0);
                Span<T> values = new Span<T>(copy, 0, Collection.Count);

                Span<byte> buffer = MemoryMarshal.Cast<T, byte>(copy.AsSpan(0, Collection.Count));
                stream.Write(buffer);
            }
            finally
            {
                ArrayPool<T>.Shared.Return(copy);
            }
        }
        #endregion
    }
}

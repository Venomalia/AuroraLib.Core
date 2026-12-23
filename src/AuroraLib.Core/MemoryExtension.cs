using AuroraLib.Core.Internal;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AuroraLib.Core
{
    public static partial class MemoryExtension
    {
        #region ToHexString

        /// <summary>
        /// Converts a sequence of bytes into a hexadecimal string.
        /// </summary>
        /// <param name="bytes">The bytes to convert.</param>
        /// <returns>A string containing the hexadecimal representation of the input bytes. </returns>
        [DebuggerStepThrough]
        public static string ToHexString(this ReadOnlySpan<byte> bytes)
#if NET6_0_OR_GREATER
            => Convert.ToHexString(bytes);
#else
        {
            char[] result = new char[bytes.Length * 2];

            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                result[i * 2] = ToHex(b >> 4);
                result[i * 2 + 1] = ToHex(b & 0xF);
            }

            return new string(result);

            static char ToHex(int v) => (char)(v < 10 ? (v & 0xF) + '0' : (v & 0xF) - 10 + 'A');
        }
#endif

        /// <inheritdoc cref="ToHexString(ReadOnlySpan{byte})"/>
        [DebuggerStepThrough]
        public static string ToHexString(this Span<byte> bytes) => ToHexString((ReadOnlySpan<byte>)bytes);

        #endregion

        #region Contains

        /// <summary>
        /// Determines if the given span contains the specified sequence of values.
        /// </summary>
        /// <typeparam name="T">The type of elements in the span, which must implement <see cref="IEquatable{T}"/>.</typeparam>
        /// <param name="values">The span to search in.</param>
        /// <param name="sequence">The sequence of values to check for in the span.</param>
        /// <returns><c>true</c> if the span contains the specified sequence; otherwise, <c>false</c>.</returns>
        [DebuggerStepThrough]
        public static bool Contains<T>(this ReadOnlySpan<T> values, ReadOnlySpan<T> sequence) where T : IEquatable<T>
            => values.IndexOf(sequence) != -1;

        /// <inheritdoc cref="Contains{T}(ReadOnlySpan{T}, ReadOnlySpan{T})"/>
        [DebuggerStepThrough]
        public static bool Contains<T>(this Span<T> values, ReadOnlySpan<T> sequence) where T : IEquatable<T>
            => values.IndexOf(sequence) != -1;

        #endregion

        #region As-
        /// <summary>
        /// Converts a ReadOnlySpan of bytes to an <see cref="UnmanagedMemoryStream"/>.
        /// </summary>
        /// <param name="data">The ReadOnlySpan of bytes to be converted.</param>
        /// <returns>An <see cref="UnmanagedMemoryStream"/> that allows read-only access to the data.</returns>
        public unsafe static UnmanagedMemoryStream AsReadOnlyStream(this ReadOnlySpan<byte> data)
        {
            fixed (byte* ptr = data)
            {
                return new UnmanagedMemoryStream(ptr, data.Length);
            }
        }

        /// <summary>
        /// Converts an instance of an unmanaged type to a span of bytes.
        /// </summary>
        /// <typeparam name="T">The type of the buffer.</typeparam>
        /// <param name="buffer">The buffer to convert to bytes.</param>
        /// <returns>A span of bytes representing the same memory as the original buffer.</returns>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if NET8_0_OR_GREATER
        public static Span<byte> AsBytes<T>(this ref T buffer) where T : unmanaged
            => MemoryMarshal.AsBytes(new Span<T>(ref buffer));
#elif NET6_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        public static Span<byte> AsBytes<T>(this ref T buffer) where T : unmanaged
        {
            ref byte bRef = ref Unsafe.As<T, byte>(ref buffer);
            return MemoryMarshal.CreateSpan(ref bRef, Unsafe.SizeOf<T>());
        }
#else
        public unsafe static Span<byte> AsBytes<T>(this ref T buffer) where T : unmanaged
        {
            fixed (T* bytePtr = &buffer)
            {
                return new Span<byte>(bytePtr, sizeof(T));
            }
        }
#endif

        /// <summary>
        /// Casts an array of one primitive type <typeparamref name="TFrom"/> to a span of another primitive type <typeparamref name="TTo"/>.
        /// </summary>
        /// <typeparam name="TFrom">The type of elements in the source array.</typeparam>
        /// <typeparam name="TTo">The type of elements in the resulting span.</typeparam>
        /// <param name="buffer">The source array to convert.</param>
        /// <returns>A span containing the elements converted from the source array.</returns>
        [DebuggerStepThrough]
        public unsafe static Span<TTo> ToSpan<TFrom, TTo>(this TFrom[] buffer) where TFrom : unmanaged where TTo : unmanaged
        {
            int fromSize = sizeof(TFrom);
            int toSize = sizeof(TTo);

            if (fromSize == 0 || toSize == 0)
                throw new ArgumentException($"Size of {nameof(TFrom)} and {nameof(TTo)} must be non-zero.");

            int toLength = buffer.Length * fromSize / toSize;
            if (toLength * toSize != buffer.Length * fromSize)
                throw new ArgumentException($"Buffer length is not a multiple of the target type size of {nameof(TTo)}.");

#if NET6_0_OR_GREATER 
            ref TTo toRef = ref Unsafe.As<TFrom, TTo>(ref MemoryMarshal.GetArrayDataReference(buffer));
            return MemoryMarshal.CreateSpan(ref toRef, toLength);
#else
            fixed (TFrom* ptr = buffer)
            {
                return new Span<TTo>(ptr, toLength);
            }
#endif
        }

        #endregion

        #region SequenceGetHashCode

        /// <summary>
        /// Computes the hash code for the elements in the specified span.
        /// </summary>
        /// <typeparam name="T">The type of elements in the sequences.</typeparam>
        /// <param name="span">The read-only span of elements to compute the hash code from.</param>
        /// <returns>The computed hash code.</returns>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int SequenceGetHashCode<T>(this ReadOnlySpan<T> span) where T : unmanaged
        {
#if NET20_OR_GREATER || NETSTANDARD2_0
            unchecked
            {
                int hash = 17;
                foreach (T item in span)
                {
                    hash = hash * 31 + item.GetHashCode();
                }
                return hash;
            }
#else

#if !NETSTANDARD
            // If char use string implementation
            if (typeof(T) == typeof(char))
            {
                ReadOnlySpan<char> chars = MemoryMarshal.Cast<T, char>(span);
                return string.GetHashCode(chars);
            }
#endif
            HashCode gen = default;
#if NET6_0_OR_GREATER 
            ReadOnlySpan<byte> buffer = MemoryMarshal.Cast<T, byte>(span);
            gen.AddBytes(buffer);
#else
            foreach (T b in span)
            {
                gen.Add(b);
            }
#endif
            return gen.ToHashCode();
#endif
        }

        /// <inheritdoc cref="SequenceGetHashCode{T}(ReadOnlySpan{T})"/>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int SequenceGetHashCode<T>(this Span<T> span) where T : unmanaged
            => ((ReadOnlySpan<T>)span).SequenceGetHashCode();

        /// <inheritdoc cref="SequenceGetHashCode{T}(ReadOnlySpan{T})"/>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int SequenceGetHashCode<T>(this T[] array) where T : unmanaged
            => array.AsSpan().SequenceGetHashCode();

        #endregion

        #region Cast
        /// <summary>
        /// Casts a Memory of one primitive type <typeparamref name="TFrom"/> to another primitive type <typeparamref name="TTo"/> without copying its underlying data.
        /// </summary>
        /// <typeparam name="TFrom">The source element type.</typeparam>
        /// <typeparam name="TTo">The target element type.</typeparam>
        /// <param name="memory">The memory instance to cast.</param>
        /// <returns>A new <see cref="Memory{TTo}"/> instance that represents the same underlying data.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Memory<TTo> Cast<TFrom, TTo>(this Memory<TFrom> memory) where TFrom : struct where TTo : struct
        {
            MemoryHelper helper = Unsafe.As<Memory<TFrom>, MemoryHelper>(ref memory);
            // If the underlying object implements IMemoryCast, perform a memory cast using the CastMemory method
            if (helper.Object is IMemoryCast castMemory)
                return castMemory.CastMemory<TTo>();

            // If the underlying object is a TFrom[] array and the sizes of TFrom and TTo match, perform a direct cast
            if (helper.Object is TFrom[] && Unsafe.SizeOf<TFrom>() == Unsafe.SizeOf<TTo>())
                return Unsafe.As<Memory<TFrom>, Memory<TTo>>(ref memory);

            // Use MemoryCastManager for dynamic memory conversion
            return new MemoryCastManager<TFrom, TTo>(memory).Memory;
        }

        /// <summary>
        /// Casts a ReadOnlyMemory of one primitive type <typeparamref name="TFrom"/> to another primitive type <typeparamref name="TTo"/> without copying its underlying data.
        /// </summary>
        /// <typeparam name="TFrom">The source element type.</typeparam>
        /// <typeparam name="TTo">The target element type.</typeparam>
        /// <param name="memory">The memory instance to cast.</param>
        /// <returns>A new <see cref="ReadOnlyMemory{TTo}"/> instance that represents the same underlying data.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyMemory<TTo> Cast<TFrom, TTo>(this ReadOnlyMemory<TFrom> memory) where TFrom : struct where TTo : struct
        {
            Memory<TFrom> mem = Unsafe.As<ReadOnlyMemory<TFrom>, Memory<TFrom>>(ref memory);
            return mem.Cast<TFrom, TTo>();
        }

        private readonly struct MemoryHelper
        {
            public readonly object? Object;
            public readonly int Index;
            public readonly int Length;
        }
        #endregion

        #region StringConcat
#if NET5_0_OR_GREATER
        /// <inheritdoc cref="string.Concat(ReadOnlySpan{char}, ReadOnlySpan{char})"/>
        public static string StringConcat(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2)
            => string.Concat(path1, path2);

        /// <inheritdoc cref="string.Concat(ReadOnlySpan{char}, ReadOnlySpan{char}, ReadOnlySpan{char})"/>
        public static string StringConcat(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3)
            => string.Concat(path1, path2, path3);

        /// <inheritdoc cref="string.Concat(ReadOnlySpan{char}, ReadOnlySpan{char}, ReadOnlySpan{char}, ReadOnlySpan{char})"/>
        public static string StringConcat(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, ReadOnlySpan<char> path4)
            => string.Concat(path1, path2, path3, path4);
#else

        public static string StringConcat(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2)
        {
            int capacity = path1.Length + path2.Length;
            string str = CreateStringWithCapacity(capacity, out Span<char> strSpan);

            path1.CopyTo(strSpan);
            strSpan = strSpan.Slice(path1.Length);
            path2.CopyTo(strSpan);
            return str;
        }

        public static string StringConcat(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3)
        {
            int capacity = path1.Length + path2.Length + path3.Length;
            string str = CreateStringWithCapacity(capacity, out Span<char> strSpan);

            path1.CopyTo(strSpan);
            strSpan = strSpan.Slice(path1.Length);
            path2.CopyTo(strSpan);
            strSpan = strSpan.Slice(path2.Length);
            path3.CopyTo(strSpan);
            return str;
        }

        public static string StringConcat(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, ReadOnlySpan<char> path4)
        {
            int capacity = path1.Length + path2.Length + path3.Length + path4.Length;
            string str = CreateStringWithCapacity(capacity, out Span<char> strSpan);

            path1.CopyTo(strSpan);
            strSpan = strSpan.Slice(path1.Length);
            path2.CopyTo(strSpan);
            strSpan = strSpan.Slice(path2.Length);
            path3.CopyTo(strSpan);
            strSpan = strSpan.Slice(path3.Length);
            path4.CopyTo(strSpan);
            return str;
        }

        private static string CreateStringWithCapacity(int capacity, out Span<char> chars)
        {
            string str = new string('\0', capacity);
            chars = MemoryMarshal.AsMemory(str.AsMemory()).Span;
            return str;
        }

        /// <see cref="string.Contains(string)"/>
        public static bool Contains(this string @this, char value) => @this.IndexOf(value) >= 0;


#endif
        #endregion

    }
}

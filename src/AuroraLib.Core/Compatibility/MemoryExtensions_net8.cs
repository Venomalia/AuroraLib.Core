#if !NET8_0_OR_GREATER
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

#pragma warning disable IDE0130
namespace AuroraLib.Core
#pragma warning restore IDE0130
{
    public static partial class MemoryExtensions
    {
        #region ContainsAny
        /// <summary>
        /// Determines if the given span contains any of the specified values.
        /// </summary>
        /// <typeparam name="T">The type of elements in the span, which must implement <see cref="IEquatable{T}"/>.</typeparam>
        /// <param name="span">The span to search in.</param>
        /// <param name="value0">The first value to check for in the span.</param>
        /// <param name="value1">The second value to check for in the span.</param>
        /// <param name="value2">The third value to check for in the span.</param>
        /// <returns><c>true</c> if the span contains any of the specified values; otherwise, <c>false</c>.</returns>
        [DebuggerStepThrough]
        public static bool ContainsAny<T>(this ReadOnlySpan<T> span, T value0, T value1, T value2) where T : IEquatable<T>
            => span.IndexOfAny(value0, value1, value2) >= 0;

        /// <inheritdoc cref="ContainsAny{T}(ReadOnlySpan{T}, T, T, T)"/>
        [DebuggerStepThrough]
        public static bool ContainsAny<T>(this Span<T> span, T value0, T value1, T value2) where T : IEquatable<T>
            => span.IndexOfAny(value0, value1, value2) >= 0;

        /// <inheritdoc cref="ContainsAny{T}(ReadOnlySpan{T}, T, T, T)"/>
        [DebuggerStepThrough]
        public static bool ContainsAny<T>(this ReadOnlySpan<T> span, T value0, T value1) where T : IEquatable<T>
            => span.IndexOfAny(value0, value1) >= 0;

        /// <inheritdoc cref="ContainsAny{T}(ReadOnlySpan{T}, T, T, T)"/>
        [DebuggerStepThrough]
        public static bool ContainsAny<T>(this Span<T> span, T value0, T value1) where T : IEquatable<T>
            => span.IndexOfAny(value0, value1) >= 0;

        /// <summary>
        /// Searches for any occurrence of any of the specified <paramref name="values"/> and returns true if found. If not found, returns false.
        /// </summary>
        /// <param name="span">The span to search.</param>
        /// <param name="values">The set of values to search for.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ContainsAny<T>(this ReadOnlySpan<T> span, ReadOnlySpan<T> values) where T : IEquatable<T>? =>
            span.IndexOfAny(values) >= 0;

        /// <inheritdoc cref="ContainsAny{T}(ReadOnlySpan{T}, ReadOnlySpan{T})"/>
        [DebuggerStepThrough]
        public static bool ContainsAny<T>(this Span<T> span, ReadOnlySpan<T> values) where T : IEquatable<T>
            => span.IndexOfAny(values) >= 0;

        #endregion

        #region Replace

        /// <summary>
        /// Replaces all occurrences of a specified value in a span with a new value.
        /// </summary>
        /// <typeparam name="T">The type of elements in the span.</typeparam>
        /// <param name="span">The span that contains the elements to modify.</param>
        /// <param name="oldValue">The value to search for in the span.</param>
        /// <param name="newValue">The value to replace the <paramref name="oldValue"/> with.</param>
        [DebuggerStepThrough]
        public static void Replace<T>(this Span<T> span, T oldValue, T newValue) where T : IEquatable<T>
        {
            if (oldValue.Equals(newValue))
                return;

            for (int i = 0; i < span.Length; i++)
            {
                if (span[i].Equals(oldValue))
                {
                    span[i] = newValue;
                }
            }
        }

        #endregion

        #region Count
        /// <summary>
        /// Counts the occurrences of a specific <paramref name="value"/> of <typeparamref name="T"/> in a <see cref="ReadOnlySpan{T}"/>.
        /// </summary>
        /// <typeparam name="T">The type of elements in the sequences.</typeparam>
        /// <param name="span">The read-only span to count the occurrences in.</param>
        /// <param name="value">The value to count.</param>
        /// <returns>The number of occurrences of the value in the span.</returns>
        [DebuggerStepThrough]
        public static int Count<T>(this ReadOnlySpan<T> span, T value) where T : IEquatable<T>
        {
            int count = 0;
            foreach (var item in span)
            {
                if (value.Equals(item))
                {
                    count++;
                }
            }

            return count;
        }

        /// <inheritdoc cref="Count{T}(ReadOnlySpan{T}, T)"/>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Count<T>(this Span<T> span, T value) where T : IEquatable<T>
            => ((ReadOnlySpan<T>)span).Count(value);
        #endregion
    }
}
#endif

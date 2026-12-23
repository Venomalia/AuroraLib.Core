#if !NET6_0_OR_GREATER
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

#pragma warning disable IDE0130
namespace System.Runtime.InteropServices
#pragma warning restore IDE0130
{
    /// <summary>
    /// An unsafe class that provides a set of methods to access the underlying data representations of collections.
    /// </summary>
    public static class CollectionsMarshal
    {
        /// <summary>
        /// Get a <see cref="Span{T}"/> view over a <see cref="List{T}"/>'s data.
        /// Items should not be added or removed from the <see cref="List{T}"/> while the <see cref="Span{T}"/> is in use.
        /// </summary>
        /// <param name="list">The list to get the data view over.</param>
        /// <typeparam name="T">The type of the elements in the list.</typeparam>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<T> AsSpan<T>(List<T>? list)
        {
            Span<T> span = default;
            if (list != null)
            {
                span = ListItemsField<T>.AsSpan(list);
            }

            return span;
        }

        private static class ListItemsField<T>
        {
            public static Span<T> AsSpan(List<T> list) => ((T[])Field.GetValue(list)).AsSpan(0, list.Count);

            private static readonly FieldInfo Field =
                typeof(List<T>).GetField(
                    "_items",
                    BindingFlags.NonPublic | BindingFlags.Instance);
        }
    }
}

#endif

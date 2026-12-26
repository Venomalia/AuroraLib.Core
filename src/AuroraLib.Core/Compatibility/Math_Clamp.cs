#if !NET8_0_OR_GREATER  
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

#pragma warning disable IDE0130
namespace System
#pragma warning restore IDE0130
{
    public static class MathExtension
    {
        /// <summary>
        /// Returns a value of <typeparamref name="T"/> clamped between the specified minimum and maximum values.
        /// </summary>
        /// <typeparam name="T">The type of value to clamp.</typeparam>
        /// <param name="val">The value to clamp.</param>
        /// <param name="min">The minimum value to clamp to.</param>
        /// <param name="max">The maximum value to clamp to.</param>
        /// <returns>The clamped value.</returns>
        [DebuggerStepThrough]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Clamp<T>(this T val, T min, T max) where T : struct, IComparable<T>, IComparable
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("Minimum value cannot be greater than maximum value.");

            if (val.CompareTo(min) < 0)
                return min;
            else if (val.CompareTo(max) > 0)
                return max;
            return val;
        }
    }
}
#endif

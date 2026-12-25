#if NET20_OR_GREATER || NETSTANDARD2_0
using System.Runtime.CompilerServices;

#pragma warning disable IDE0130
namespace System
#pragma warning restore IDE0130
{
    public static class MathF
    {
        public const float E = 2.71828183f;

        public const float PI = 3.14159265f;

        public const float Tau = 6.283185307f;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Abs(float x) => Math.Abs(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Max(float x, float y) => Math.Max(x, y);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Min(float x, float y) => Math.Min(x, y);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Floor(float x) => (float)Math.Floor(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Ceiling(float x) => (float)Math.Ceiling(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Acos(float x) => (float)Math.Acos(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Asin(float x) => (float)Math.Asin(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Atan(float x) => (float)Math.Atan(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Atan2(float y, float x) => (float)Math.Atan2(y, x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Cos(float x) => (float)Math.Cos(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Cosh(float x) => (float)Math.Cosh(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Exp(float x) => (float)Math.Exp(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Log(float x) => (float)Math.Log(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Log10(float x) => (float)Math.Log10(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Pow(float x, float y) => (float)Math.Pow(x, y);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Sign(float x) => (float)Math.Sign(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Sin(float x) => (float)Math.Sin(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Sinh(float x) => (float)Math.Sinh(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Tan(float x) => (float)Math.Tan(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Tanh(float x) => (float)Math.Tanh(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Sqrt(float x) => (float)Math.Sqrt(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Round(float x) => (float)Math.Round(x);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Truncate(float x) => (float)Math.Truncate(x);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float IEEERemainder(float x, float y) => (float)Math.IEEERemainder(x, y);
    }
}
#endif

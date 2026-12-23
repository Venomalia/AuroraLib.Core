#if NET20_OR_GREATER || NETSTANDARD2_0
#pragma warning disable IDE0130
namespace System.Text
#pragma warning restore IDE0130
{
    public static class EncodingExtension
    {

        /// <inheritdoc cref="Encoding.GetString(byte[])"/>
        public static unsafe string GetString(this Encoding encoding, ReadOnlySpan<byte> bytes)
        {
            if (bytes.IsEmpty)
                return string.Empty;

            fixed (byte* bytePtr = bytes)
                return encoding.GetString(bytePtr, bytes.Length);
        }

        /// <inheritdoc cref="Encoding.GetBytes(char*, int, byte*, int)"/>
        public static unsafe int GetBytes(this Encoding encoding, ReadOnlySpan<char> chars, Span<byte> bytes)
        {
            if (chars.IsEmpty)
                return 0;

            fixed (char* charPtr = chars)
            fixed (byte* bytePtr = bytes)
                return encoding.GetBytes(charPtr, chars.Length, bytePtr, bytes.Length);
        }

        /// <inheritdoc cref="Encoding.GetChars(byte*, int, char*, int)"/>
        public static unsafe int GetChars(this Encoding encoding, ReadOnlySpan<byte> bytes, Span<char> chars)
        {
            if (chars.IsEmpty)
                return 0;

            fixed (char* charPtr = chars)
            fixed (byte* bytePtr = bytes)
                return encoding.GetChars(bytePtr, bytes.Length, charPtr, chars.Length);
        }

        /// <inheritdoc cref="Encoding.GetByteCount(char[])"/>
        public static unsafe int GetByteCount(this Encoding encoding, ReadOnlySpan<char> chars)
        {
            if (chars.IsEmpty)
                return 0;

            fixed (char* charPtr = chars)
                return encoding.GetByteCount(charPtr, chars.Length);
        }
    }
}
#endif

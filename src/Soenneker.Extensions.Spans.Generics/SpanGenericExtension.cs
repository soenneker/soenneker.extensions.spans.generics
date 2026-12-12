using System;
using System.Runtime.InteropServices;
using System.Numerics;
using System.Security.Cryptography;

namespace Soenneker.Extensions.Spans.Generics;

/// <summary>
/// Various helpful generic span extension methods
/// </summary>
public static class SpanGenericExtension
{
    /// <summary>
    /// Randomly shuffles the elements of the specified span using a cryptographically secure random number generator.
    /// </summary>
    /// <remarks>This method performs an in-place shuffle of the span using the Fisher–Yates algorithm and a
    /// secure random source. The original order of elements in the span will be lost after shuffling. This method is
    /// suitable for scenarios where predictable randomness must be avoided, such as shuffling sensitive data.</remarks>
    /// <typeparam name="T">The type of elements in the span to shuffle.</typeparam>
    /// <param name="span">The span whose elements will be shuffled in place.</param>
    public static void SecureShuffle<T>(this Span<T> span)
    {
        if (span.Length < 2)
            return;

        Span<uint> random = stackalloc uint[64];
        int available = 0;
        for (int i = span.Length - 1; i > 0; i--)
        {
            // Mask to the next power of two and reject out-of-range values to avoid modulo bias.
            uint mask = BitOperations.RoundUpToPowerOf2((uint)i + 1) - 1;
            int j;
            do
            {
                if (available == 0)
                {
                    available = Math.Min(random.Length, i + 1);
                    RandomNumberGenerator.Fill(MemoryMarshal.AsBytes(random[..available]));
                }

                j = (int)(random[--available] & mask);
            } while (j > i);

            (span[i], span[j]) = (span[j], span[i]);
        }
    }
}

// --------------------------------------------------------------------------------
// Copyright (C) 2026 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

namespace LeetCode.Algorithms.LongestMirrorSubsequence;

/// <inheritdoc />
/// <remarks>
///     Suffix subset-sum states by count are precomputed for every start index, and prefix states are built
///     incrementally; each split point and each middle element is matched against them. The reachable sums of each
///     count are packed into bits of stack-allocated ulong words, so adding an element is a bit shift.
/// </remarks>
public sealed class LongestMirrorSubsequenceDynamicProgramming : ILongestMirrorSubsequence
{
    private const int MaxAbsoluteValue = 20;

    private const int BitsPerWord = 64;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n^2 * m), where n is the length of the nums array and m is the maximum absolute value
    ///     Space complexity - O(n^2 * m)
    /// </remarks>
    public int LongestMirrorSubsequence(int[] nums)
    {
        var n = nums.Length;

        var halfLength = n / 2;
        var maxSum = MaxAbsoluteValue * halfLength;
        var sumRange = (2 * maxSum) + 1;
        var wordsCount = (sumRange + BitsPerWord - 1) / BitsPerWord;
        var layerLength = (halfLength + 1) * wordsCount;

        Span<ulong> suffixes = stackalloc ulong[(n + 1) * layerLength];

        SetBit(suffixes.Slice(n * layerLength, wordsCount), maxSum);

        for (var i = n - 1; i >= 0; i--)
        {
            var num = nums[i];

            var nextLayer = suffixes.Slice((i + 1) * layerLength, layerLength);
            var layer = suffixes.Slice(i * layerLength, layerLength);

            nextLayer.CopyTo(layer);

            AddElement(nextLayer, layer, num, wordsCount);
        }

        Span<ulong> prefixes = stackalloc ulong[layerLength];

        SetBit(prefixes, maxSum);

        var result = 1;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            var evenSuffixes = suffixes.Slice(i * layerLength, layerLength);
            var oddSuffixes = suffixes.Slice((i + 1) * layerLength, layerLength);

            var evenCount = GetLargestCommonCount(prefixes, evenSuffixes, wordsCount);
            var oddCount = GetLargestCommonCount(prefixes, oddSuffixes, wordsCount);

            result = Math.Max(result, 2 * evenCount);
            result = Math.Max(result, (2 * oddCount) + 1);

            AddElement(prefixes, prefixes, num, wordsCount);
        }

        return result;
    }

    /// <summary>
    ///     Sets a single bit in a span of words.
    /// </summary>
    /// <param name="words">The words holding the bits.</param>
    /// <param name="bitIndex">The index of the bit to set.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static void SetBit(Span<ulong> words, int bitIndex)
    {
        var wordIndex = bitIndex / BitsPerWord;
        var bitOffset = bitIndex % BitsPerWord;

        words[wordIndex] |= 1UL << bitOffset;
    }

    /// <summary>
    ///     Adds an element to every state of the source layer, writing each count's shifted sums into the next count of
    ///     the target layer. Counts are processed in descending order, so the source and the target may be the same
    ///     layer.
    /// </summary>
    /// <param name="source">The layer of states the element is added to, one row of words per count.</param>
    /// <param name="target">The layer that receives the new states, one row of words per count.</param>
    /// <param name="num">The element to add.</param>
    /// <param name="wordsCount">The number of words in each row.</param>
    /// <remarks>
    ///     Time complexity - O(n * m), where n is the length of the nums array and m is the maximum absolute value
    ///     Space complexity - O(1)
    /// </remarks>
    private static void AddElement(ReadOnlySpan<ulong> source, Span<ulong> target, int num, int wordsCount)
    {
        var halfLength = (source.Length / wordsCount) - 1;

        for (var count = halfLength - 1; count >= 0; count--)
        {
            var sourceRow = source.Slice(count * wordsCount, wordsCount);
            var targetRow = target.Slice((count + 1) * wordsCount, wordsCount);

            OrShifted(sourceRow, targetRow, num);
        }
    }

    /// <summary>
    ///     Combines the source bits, shifted towards higher sums by the given amount, into the target bits.
    /// </summary>
    /// <param name="source">The bits to shift.</param>
    /// <param name="target">The bits that receive the shifted source bits.</param>
    /// <param name="shift">The shift amount; negative values shift towards lower sums.</param>
    /// <remarks>
    ///     Time complexity - O(w), where w is the number of words in the source
    ///     Space complexity - O(1)
    /// </remarks>
    private static void OrShifted(ReadOnlySpan<ulong> source, Span<ulong> target, int shift)
    {
        var wordsCount = source.Length;

        if (shift == 0)
        {
            for (var i = 0; i < wordsCount; i++)
            {
                target[i] |= source[i];
            }

            return;
        }

        if (shift > 0)
        {
            for (var i = 0; i < wordsCount; i++)
            {
                target[i] |= source[i] << shift;
            }

            for (var i = 1; i < wordsCount; i++)
            {
                target[i] |= source[i - 1] >> (BitsPerWord - shift);
            }

            return;
        }

        var rightShift = -shift;

        for (var i = 0; i < wordsCount; i++)
        {
            target[i] |= source[i] >> rightShift;
        }

        for (var i = 0; i < wordsCount - 1; i++)
        {
            target[i] |= source[i + 1] << (BitsPerWord - rightShift);
        }
    }

    /// <summary>
    ///     Finds the largest count of elements for which some sum is reachable both by the prefix states and by the
    ///     suffix states.
    /// </summary>
    /// <param name="prefixes">The reachable prefix states, one row of words per count.</param>
    /// <param name="suffixes">The reachable suffix states, one row of words per count.</param>
    /// <param name="wordsCount">The number of words in each row.</param>
    /// <returns>The largest count shared by both sides with an equal sum.</returns>
    /// <remarks>
    ///     Time complexity - O(n * m), where n is the length of the nums array and m is the maximum absolute value
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetLargestCommonCount(ReadOnlySpan<ulong> prefixes, ReadOnlySpan<ulong> suffixes,
        int wordsCount)
    {
        var halfLength = (prefixes.Length / wordsCount) - 1;

        for (var count = halfLength; count > 0; count--)
        {
            var prefixRow = prefixes.Slice(count * wordsCount, wordsCount);
            var suffixRow = suffixes.Slice(count * wordsCount, wordsCount);

            var hasCommonSum = HasCommonBit(prefixRow, suffixRow);

            if (hasCommonSum)
            {
                return count;
            }
        }

        return 0;
    }

    /// <summary>
    ///     Checks whether two spans of words have a set bit at the same position.
    /// </summary>
    /// <param name="first">The first span of words.</param>
    /// <param name="second">The second span of words.</param>
    /// <returns>true if some bit is set in both spans; otherwise, false.</returns>
    /// <remarks>
    ///     Time complexity - O(w), where w is the number of words in the spans
    ///     Space complexity - O(1)
    /// </remarks>
    private static bool HasCommonBit(ReadOnlySpan<ulong> first, ReadOnlySpan<ulong> second)
    {
        var commonBits = 0UL;

        for (var i = 0; i < first.Length; i++)
        {
            commonBits |= first[i] & second[i];
        }

        return commonBits > 0;
    }
}
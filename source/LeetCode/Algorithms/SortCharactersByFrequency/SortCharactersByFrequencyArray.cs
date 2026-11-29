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

namespace LeetCode.Algorithms.SortCharactersByFrequency;

/// <inheritdoc />
/// <remarks>
///     The first pass counts every character into a span of character and count pairs, the pairs are sorted by
///     decreasing count and then by increasing character code, and the second pass fills each character's run into the
///     result.
/// </remarks>
public sealed class SortCharactersByFrequencyArray : ISortCharactersByFrequency
{
    private const int CharsCount = 128;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public string FrequencySort(string s)
    {
        var n = s.Length;

        Span<(char Char, int Count)> charCounts = stackalloc (char Char, int Count)[CharsCount];

        for (var i = 0; i < n; i++)
        {
            var c = s[i];

            charCounts[c].Char = c;
            charCounts[c].Count++;
        }

        charCounts.Sort(static (first, second) =>
        {
            var countComparison = second.Count.CompareTo(first.Count);

            return countComparison != 0 ? countComparison : first.Char.CompareTo(second.Char);
        });

        return string.Create<ReadOnlySpan<(char Char, int Count)>>(n, charCounts, FillResult);
    }

    /// <summary>
    ///     Fills <paramref name="result" /> with the runs of the characters in <paramref name="sortedCharCounts" />, in
    ///     their sorted order.
    /// </summary>
    /// <param name="result">The memory of the new string to fill.</param>
    /// <param name="sortedCharCounts">The character and count pairs sorted by decreasing count.</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static void FillResult(Span<char> result, ReadOnlySpan<(char Char, int Count)> sortedCharCounts)
    {
        var n = result.Length;

        var resultIndex = 0;

        for (var i = 0; resultIndex < n; i++)
        {
            var (c, count) = sortedCharCounts[i];

            for (var j = 0; j < count; j++)
            {
                result[resultIndex] = c;

                resultIndex++;
            }
        }
    }
}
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

namespace LeetCode.Algorithms.TotalCharacterScore;

/// <inheritdoc />
public sealed class TotalCharacterScoreLookup : ITotalCharacterScore
{
    private const int AlphabetLength = 'z' - 'a' + 1;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(1)
    /// </remarks>
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var n = word.Length;
        var m = chars.Length;

        Span<int> charsLookup = stackalloc int[AlphabetLength];

        for (var i = 0; i < m; i++)
        {
            var c = chars[i];

            var charIndex = GetIndex(c);

            charsLookup[charIndex] = limits[i];
        }

        var result = 0;

        for (var i = 0; i < n; i++)
        {
            var c = word[i];

            var charIndex = GetIndex(c);

            if (charsLookup[charIndex] == 0)
            {
                continue;
            }

            result++;

            charsLookup[charIndex]--;
        }

        return result;
    }

    /// <summary>
    ///     Gets the zero-based position of <paramref name="c" /> in the alphabet.
    /// </summary>
    /// <param name="c">The lowercase letter.</param>
    /// <returns>The index from 0 for 'a' to 25 for 'z'.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetIndex(char c)
    {
        return c - 'a';
    }
}
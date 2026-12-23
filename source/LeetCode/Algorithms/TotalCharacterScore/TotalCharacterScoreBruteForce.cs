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
public sealed class TotalCharacterScoreBruteForce : ITotalCharacterScore
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n * m)
    ///     Space complexity - O(1)
    /// </remarks>
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var n = word.Length;

        var result = 0;

        for (var i = 0; i < n; i++)
        {
            var c = word[i];

            var charIndex = chars.IndexOf(c);

            if (charIndex < 0 || limits[charIndex] == 0)
            {
                continue;
            }

            result++;

            limits[charIndex]--;
        }

        return result;
    }
}
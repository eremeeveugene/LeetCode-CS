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

using System.Text;

namespace LeetCode.Algorithms.ReplaceAllDigitsWithCharacters;

/// <inheritdoc />
public sealed class ReplaceAllDigitsWithCharactersStringBuilder : IReplaceAllDigitsWithCharacters
{
    private const char FirstDigit = '0';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public string ReplaceDigits(string s)
    {
        var n = s.Length;

        var stringBuilder = new StringBuilder(s);

        for (var i = 1; i < n; i += 2)
        {
            var letter = stringBuilder[i - 1];

            var digit = GetDigit(stringBuilder[i]);

            stringBuilder[i] = Shift(letter, digit);
        }

        return stringBuilder.ToString();
    }

    /// <summary>
    ///     Gets the character that is <paramref name="x" /> positions after <paramref name="c" />.
    /// </summary>
    /// <param name="c">The lowercase English letter to shift.</param>
    /// <param name="x">The number of positions to shift by.</param>
    /// <returns>The shifted character.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static char Shift(char c, int x)
    {
        return (char)(c + x);
    }

    /// <summary>
    ///     Gets the numeric value of a decimal digit character.
    /// </summary>
    /// <param name="c">The decimal digit character.</param>
    /// <returns>The numeric value of <paramref name="c" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetDigit(char c)
    {
        return c - FirstDigit;
    }
}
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

namespace LeetCode.Algorithms.ReplaceAllDigitsWithCharacters;

/// <inheritdoc />
public sealed class ReplaceAllDigitsWithCharactersSpan : IReplaceAllDigitsWithCharacters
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

        Span<char> result = stackalloc char[n];

        for (var i = 0; i < n; i++)
        {
            var c = s[i];

            if (i % 2 == 0)
            {
                result[i] = c;

                continue;
            }

            var letter = s[i - 1];

            var digit = GetDigit(c);

            result[i] = Shift(letter, digit);
        }

        return new string(result);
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
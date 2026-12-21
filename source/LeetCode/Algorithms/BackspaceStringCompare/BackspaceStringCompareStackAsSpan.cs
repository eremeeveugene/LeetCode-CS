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

namespace LeetCode.Algorithms.BackspaceStringCompare;

/// <inheritdoc />
public sealed class BackspaceStringCompareStackAsSpan : IBackspaceStringCompare
{
    private const char Backspace = '#';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(n + m)
    /// </remarks>
    public bool BackspaceCompare(string s, string t)
    {
        Span<char> sTypedChars = stackalloc char[s.Length];
        Span<char> tTypedChars = stackalloc char[t.Length];

        var sTypedLength = Type(s, sTypedChars);
        var tTypedLength = Type(t, tTypedChars);

        return sTypedChars[..sTypedLength].SequenceEqual(tTypedChars[..tTypedLength]);
    }

    /// <summary>
    ///     Types <paramref name="text" /> into <paramref name="typedChars" />, used as a stack, where each backspace pops
    ///     the last typed character.
    /// </summary>
    /// <param name="text">The string of lowercase letters and '#' characters to type.</param>
    /// <param name="typedChars">The buffer that receives the typed characters.</param>
    /// <returns>The number of characters left in <paramref name="typedChars" /> after typing.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int Type(string text, Span<char> typedChars)
    {
        var n = text.Length;

        var typedLength = 0;

        for (var i = 0; i < n; i++)
        {
            var c = text[i];

            if (c == Backspace)
            {
                typedLength = Math.Max(0, typedLength - 1);

                continue;
            }

            typedChars[typedLength] = c;

            typedLength++;
        }

        return typedLength;
    }
}
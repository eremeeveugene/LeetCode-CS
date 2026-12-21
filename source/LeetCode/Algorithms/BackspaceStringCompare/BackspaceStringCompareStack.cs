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
public sealed class BackspaceStringCompareStack : IBackspaceStringCompare
{
    private const char Backspace = '#';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(n + m)
    /// </remarks>
    public bool BackspaceCompare(string s, string t)
    {
        var sTypedChars = Type(s);
        var tTypedChars = Type(t);

        while (sTypedChars.Count > 0 && tTypedChars.Count > 0 && sTypedChars.Peek() == tTypedChars.Peek())
        {
            sTypedChars.Pop();
            tTypedChars.Pop();
        }

        return sTypedChars.Count == 0 && tTypedChars.Count == 0;
    }

    /// <summary>
    ///     Types <paramref name="text" /> onto a stack, where each backspace pops the last typed character.
    /// </summary>
    /// <param name="text">The string of lowercase letters and '#' characters to type.</param>
    /// <returns>The stack of typed characters, with the last typed character on top.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    private static Stack<char> Type(string text)
    {
        var n = text.Length;

        var typedChars = new Stack<char>(n);

        for (var i = 0; i < n; i++)
        {
            var c = text[i];

            if (c == Backspace)
            {
                typedChars.TryPop(out _);

                continue;
            }

            typedChars.Push(c);
        }

        return typedChars;
    }
}
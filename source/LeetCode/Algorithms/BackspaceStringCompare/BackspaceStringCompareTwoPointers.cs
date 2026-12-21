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
public sealed class BackspaceStringCompareTwoPointers : IBackspaceStringCompare
{
    private const char Backspace = '#';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(1)
    /// </remarks>
    public bool BackspaceCompare(string s, string t)
    {
        var sIndex = GetTypedCharIndex(s, s.Length - 1);
        var tIndex = GetTypedCharIndex(t, t.Length - 1);

        while (sIndex >= 0 && tIndex >= 0 && s[sIndex] == t[tIndex])
        {
            sIndex = GetTypedCharIndex(s, sIndex - 1);
            tIndex = GetTypedCharIndex(t, tIndex - 1);
        }

        return sIndex < 0 && tIndex < 0;
    }

    /// <summary>
    ///     Walks <paramref name="text" /> backwards from <paramref name="index" /> and finds the closest character that is
    ///     not erased by a backspace.
    /// </summary>
    /// <param name="text">The string of lowercase letters and '#' characters.</param>
    /// <param name="index">The index to start walking backwards from.</param>
    /// <returns>The index of the closest typed character, or -1 if every remaining character is erased.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetTypedCharIndex(string text, int index)
    {
        var typedCharIndex = index;
        var backspacesCount = 0;

        while (typedCharIndex >= 0 && (text[typedCharIndex] == Backspace || backspacesCount > 0))
        {
            var c = text[typedCharIndex];

            backspacesCount += c == Backspace ? 1 : -1;

            typedCharIndex--;
        }

        return typedCharIndex;
    }
}
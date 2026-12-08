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

namespace LeetCode.Algorithms.ResultingStringAfterAdjacentRemovals;

/// <inheritdoc />
public sealed class ResultingStringAfterAdjacentRemovalsStack : IResultingStringAfterAdjacentRemovals
{
    private const int AdjacentLettersDistance = 1;
    private const int WrappedLettersDistance = 'z' - 'a';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public string ResultingString(string s)
    {
        var n = s.Length;

        var stack = new Stack<char>(n);

        for (var i = 0; i < n; i++)
        {
            var c = s[i];

            if (stack.TryPeek(out var top))
            {
                var isConsecutive = IsConsecutive(top, c);

                if (isConsecutive)
                {
                    stack.Pop();

                    continue;
                }
            }

            stack.Push(c);
        }

        var resultLength = stack.Count;

        Span<char> result = stackalloc char[resultLength];

        for (var i = resultLength - 1; i >= 0; i--)
        {
            result[i] = stack.Pop();
        }

        return new string(result);
    }

    /// <summary>
    ///     Determines whether two lowercase letters are consecutive in the circular alphabet.
    /// </summary>
    /// <param name="first">The first letter.</param>
    /// <param name="second">The second letter.</param>
    /// <returns><see langword="true" /> if the letters are consecutive; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static bool IsConsecutive(char first, char second)
    {
        var distance = Math.Abs(first - second);

        return distance is AdjacentLettersDistance or WrappedLettersDistance;
    }
}
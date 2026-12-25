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

namespace LeetCode.Algorithms.Base7;

/// <inheritdoc />
public sealed class Base7Iterative : IBase7
{
    private const int Base = 7;
    private const int MaxLength = 10;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(log n)
    /// </remarks>
    public string ConvertToBase7(int num)
    {
        Span<char> digits = stackalloc char[MaxLength];

        var startIndex = MaxLength;
        var remaining = Math.Abs(num);

        do
        {
            startIndex--;

            digits[startIndex] = (char)('0' + (remaining % Base));

            remaining /= Base;
        } while (remaining > 0);

        if (num < 0)
        {
            startIndex--;

            digits[startIndex] = '-';
        }

        return new string(digits[startIndex..]);
    }
}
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

namespace LeetCode.Algorithms.Base7;

/// <inheritdoc />
public sealed class Base7StringBuilder : IBase7
{
    private const int Base = 7;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O((log n) ^ 2)
    ///     Space complexity - O(log n)
    /// </remarks>
    public string ConvertToBase7(int num)
    {
        var resultStringBuilder = new StringBuilder();

        var remaining = Math.Abs(num);

        do
        {
            var digit = remaining % Base;

            resultStringBuilder.Insert(0, digit);

            remaining /= Base;
        } while (remaining > 0);

        if (num < 0)
        {
            resultStringBuilder.Insert(0, '-');
        }

        return resultStringBuilder.ToString();
    }
}
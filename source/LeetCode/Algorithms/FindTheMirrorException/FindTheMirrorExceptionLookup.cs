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

namespace LeetCode.Algorithms.FindTheMirrorException;

/// <inheritdoc />
public sealed class FindTheMirrorExceptionLookup : IFindTheMirrorException
{
    private const int MaxValue = 100;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int FindMirrorException(int[] nums)
    {
        var n = nums.Length;

        Span<bool> numsLookup = stackalloc bool[MaxValue + 1];

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            numsLookup[num] = true;
        }

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            var reversedNum = ReverseNumber(num);

            if (!numsLookup[reversedNum])
            {
                return num;
            }
        }

        return -1;
    }

    /// <summary>
    ///     Reverses the digits of a number, dropping any leading zeros of the result.
    /// </summary>
    /// <param name="number">The non-negative number to reverse.</param>
    /// <returns>The number formed by the reversed digits.</returns>
    /// <remarks>
    ///     Time complexity - O(log number)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int ReverseNumber(int number)
    {
        var reversedNumber = 0;

        while (number > 0)
        {
            reversedNumber = (reversedNumber * 10) + (number % 10);

            number /= 10;
        }

        return reversedNumber;
    }
}
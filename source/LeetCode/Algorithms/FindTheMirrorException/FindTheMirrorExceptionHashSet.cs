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
public sealed class FindTheMirrorExceptionHashSet : IFindTheMirrorException
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public int FindMirrorException(int[] nums)
    {
        var n = nums.Length;

        var numsHashSet = new HashSet<int>(nums);

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            var reversedNum = ReverseNumber(num);

            if (!numsHashSet.Contains(reversedNum))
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
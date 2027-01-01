// --------------------------------------------------------------------------------
// Copyright (C) 2027 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

namespace LeetCode.Algorithms.FirstBadVersion;

/// <inheritdoc cref="IFirstBadVersion" />
public sealed class FirstBadVersionBinarySearch : VersionControl, IFirstBadVersion
{
    public FirstBadVersionBinarySearch(int badVersion) : base(badVersion)
    {
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int FirstBadVersion(int n)
    {
        var left = 1;
        var right = n;

        while (left < right)
        {
            var middle = left + ((right - left) / 2);

            if (IsBadVersion(middle))
            {
                right = middle;
            }
            else
            {
                left = middle + 1;
            }
        }

        return left;
    }
}
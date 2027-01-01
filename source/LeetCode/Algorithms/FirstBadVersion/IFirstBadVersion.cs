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

/// <summary>
///     https://leetcode.com/problems/first-bad-version/description/
/// </summary>
public interface IFirstBadVersion
{
    /// <summary>
    ///     Finds the first bad version between 1 and <paramref name="n" /> using the version control API, which reports whether
    ///     a version is bad. All the versions after a bad version are also bad.
    /// </summary>
    /// <param name="n">The number of the latest version, which is always bad.</param>
    /// <returns>The number of the first bad version.</returns>
    int FirstBadVersion(int n);
}
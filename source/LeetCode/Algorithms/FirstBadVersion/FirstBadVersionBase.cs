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

/// <inheritdoc />
public abstract class FirstBadVersionBase : IFirstBadVersion
{
    private readonly int _badVersion;

    protected FirstBadVersionBase(int badVersion)
    {
        _badVersion = badVersion;
    }

    /// <inheritdoc />
    public abstract int FirstBadVersion(int n);

    /// <summary>
    ///     Determines whether <paramref name="version" /> is bad.
    /// </summary>
    /// <param name="version">The version number to check.</param>
    /// <returns><c>true</c> if the version is bad; otherwise, <c>false</c>.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    protected bool IsBadVersion(int version)
    {
        return version >= _badVersion;
    }
}
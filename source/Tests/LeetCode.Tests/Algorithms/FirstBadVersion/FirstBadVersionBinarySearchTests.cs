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

using LeetCode.Algorithms.FirstBadVersion;

namespace LeetCode.Tests.Algorithms.FirstBadVersion;

[TestClass]
public sealed class FirstBadVersionBinarySearchTests : FirstBadVersionTestsBase
{
    protected override IFirstBadVersion GetSolution(int badVersion)
    {
        return new FirstBadVersionBinarySearch(badVersion);
    }
}
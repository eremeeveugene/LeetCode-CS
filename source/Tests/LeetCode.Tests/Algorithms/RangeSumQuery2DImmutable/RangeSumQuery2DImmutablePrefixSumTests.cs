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

using LeetCode.Algorithms.RangeSumQuery2DImmutable;

namespace LeetCode.Tests.Algorithms.RangeSumQuery2DImmutable;

[TestClass]
public sealed class RangeSumQuery2DImmutablePrefixSumTests : RangeSumQuery2DImmutableTestsBase
{
    protected override IRangeSumQuery2DImmutable GetSolution(int[][] matrix)
    {
        return new RangeSumQuery2DImmutablePrefixSum(matrix);
    }
}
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

using LeetCode.Algorithms.SumOfSubarrayRanges;

namespace LeetCode.Tests.Algorithms.SumOfSubarrayRanges;

public abstract class SumOfSubarrayRangesTestsBase<T> where T : ISumOfSubarrayRanges, new()
{
    [TestMethod]
    [DataRow(new[] { 1, 2, 3 }, 4L)]
    [DataRow(new[] { 1, 3, 3 }, 4L)]
    [DataRow(new[] { 4, -2, -3, 4, 1 }, 59L)]
    [DataRow(new[] { 5 }, 0L)]
    [DataRow(new[] { -1000000000 }, 0L)]
    [DataRow(new[] { 1, 1, 1, 1 }, 0L)]
    [DataRow(new[] { 3, 2, 1 }, 4L)]
    [DataRow(new[] { 1, 2, 3, 4, 5 }, 20L)]
    [DataRow(new[] { 5, 4, 3, 2, 1 }, 20L)]
    [DataRow(new[] { 1000000000, -1000000000 }, 2000000000L)]
    [DataRow(new[] { -1000000000, 1000000000, -1000000000 }, 6000000000L)]
    [DataRow(new[] { 2, 7 }, 5L)]
    [DataRow(new[] { 7, 2 }, 5L)]
    [DataRow(new[] { 0, 0 }, 0L)]
    [DataRow(new[] { 1, -1, 1, -1 }, 12L)]
    [DataRow(new[] { 3, 1, 4, 1, 5, 9, 2, 6 }, 165L)]
    [DataRow(new[] { 10, -10, 10 }, 60L)]
    [DataRow(new[] { -5, -3, -8, -1 }, 33L)]
    [DataRow(new[] { 2, 2, 3, 3, 1, 1 }, 20L)]
    [DataRow(new[] { 6, 0, 6, 0, 6 }, 60L)]
    [DataRow(new[] { 1000000000, 1000000000, -1000000000, -1000000000 }, 8000000000L)]
    [DataRow(new[] { 9, 8, 7, 10, 1 }, 49L)]
    public void SubArrayRanges_WithInputNums_ReturnsSumOfSubarrayRanges(int[] nums, long expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.SubArrayRanges(nums);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
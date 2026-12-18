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

using LeetCode.Algorithms.MinimumSwapsToMoveZerosToEnd;

namespace LeetCode.Tests.Algorithms.MinimumSwapsToMoveZerosToEnd;

public abstract class MinimumSwapsToMoveZerosToEndTestsBase<T> where T : IMinimumSwapsToMoveZerosToEnd, new()
{
    [TestMethod]
    [DataRow(new[] { 0, 1, 0, 3, 12 }, 2)]
    [DataRow(new[] { 0, 1, 0, 2 }, 1)]
    [DataRow(new[] { 1, 2, 0 }, 0)]
    [DataRow(new[] { 0 }, 0)]
    [DataRow(new[] { 1 }, 0)]
    [DataRow(new[] { 0, 0, 0 }, 0)]
    [DataRow(new[] { 1, 2, 3 }, 0)]
    [DataRow(new[] { 0, 1 }, 1)]
    [DataRow(new[] { 1, 0 }, 0)]
    [DataRow(new[] { 0, 0, 1 }, 1)]
    [DataRow(new[] { 0, 0, 1, 1 }, 2)]
    [DataRow(new[] { 1, 0, 1, 0 }, 1)]
    [DataRow(new[] { 0, 1, 1, 1 }, 1)]
    [DataRow(new[] { 0, 0, 0, 5 }, 1)]
    [DataRow(new[] { 5, 0, 0, 0 }, 0)]
    [DataRow(new[] { 0, 100, 0, 100, 0, 100 }, 2)]
    [DataRow(new[] { 1, 0, 0, 1, 0 }, 1)]
    [DataRow(new[] { 0, 0, 0, 0, 1, 2, 3, 4 }, 4)]
    [DataRow(new[] { 100, 0, 100, 0, 100, 0 }, 1)]
    [DataRow(new[] { 0, 1, 2, 0, 3, 4, 0, 5 }, 2)]
    [DataRow(new[] { 7, 0, 8, 0, 9 }, 1)]
    [DataRow(new[] { 0, 0, 1, 0, 0, 1 }, 2)]
    [DataRow(new[] { 3, 3, 0, 3, 3, 0, 0 }, 1)]
    public void MinimumSwaps_WithInputNums_ReturnsMinimumSwapsCount(int[] nums, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.MinimumSwaps(nums);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
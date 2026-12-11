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

using LeetCode.Algorithms.MinimumAverageDifference;

namespace LeetCode.Tests.Algorithms.MinimumAverageDifference;

public abstract class MinimumAverageDifferenceTestsBase<T> where T : IMinimumAverageDifference, new()
{
    [TestMethod]
    [DataRow(new[] { 2, 5, 3, 9, 5, 3 }, 3)]
    [DataRow(new[] { 0 }, 0)]
    [DataRow(new[] { 1 }, 0)]
    [DataRow(new[] { 100000 }, 0)]
    [DataRow(new[] { 0, 0, 0 }, 0)]
    [DataRow(new[] { 0, 0, 3 }, 0)]
    [DataRow(new[] { 0, 1, 0, 1, 0, 1 }, 0)]
    [DataRow(new[] { 4, 4 }, 0)]
    [DataRow(new[] { 4, 2, 0 }, 2)]
    [DataRow(new[] { 0, 0, 0, 0, 0 }, 0)]
    [DataRow(new[] { 1, 2 }, 0)]
    [DataRow(new[] { 2, 1 }, 0)]
    [DataRow(new[] { 1, 2, 3, 4, 5 }, 0)]
    [DataRow(new[] { 5, 4, 3, 2, 1 }, 1)]
    [DataRow(new[] { 10, 0 }, 1)]
    [DataRow(new[] { 0, 10 }, 1)]
    [DataRow(new[] { 1, 1, 1, 1 }, 0)]
    [DataRow(new[] { 3, 1, 4, 1, 5, 9, 2, 6 }, 0)]
    [DataRow(new[] { 100000, 100000, 100000, 100000 }, 0)]
    [DataRow(new[] { 7, 0, 0, 0, 7 }, 1)]
    [DataRow(new[] { 0, 0, 0, 0, 1, 0, 1, 3, 4, 6, 7, 65, 32, 3, 4, 6, 7, 6, 3, 3, 1, 2, 4, 6, 7, 8, 7, 5, 3, 2, 0, 4, 0 }, 11)]
    [DataRow(new[] { 1, 100000, 1, 100000 }, 1)]
    [DataRow(new[] { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 }, 9)]
    public void MinimumAverageDifference_WithInputNums_ReturnsIndexWithMinimumAverageDifference(int[] nums, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.MinimumAverageDifference(nums);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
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

using LeetCode.Algorithms.MaximumProductOfThreeElementsAfterOneReplacement;

namespace LeetCode.Tests.Algorithms.MaximumProductOfThreeElementsAfterOneReplacement;

public abstract class MaximumProductOfThreeElementsAfterOneReplacementTestsBase<T> where T : IMaximumProductOfThreeElementsAfterOneReplacement, new()
{
    [TestMethod]
    [DataRow(new[] { -5, 7, 0 }, 3500000L)]
    [DataRow(new[] { -4, -2, -1, -3 }, 1200000L)]
    [DataRow(new[] { 0, 10, 0 }, 0L)]
    [DataRow(new[] { 0, 0, 0 }, 0L)]
    [DataRow(new[] { 1, 1, 1 }, 100000L)]
    [DataRow(new[] { -1, -1, -1 }, 100000L)]
    [DataRow(new[] { 1, 2, 3 }, 600000L)]
    [DataRow(new[] { 3, 2, 1 }, 600000L)]
    [DataRow(new[] { -3, 2, 1 }, 600000L)]
    [DataRow(new[] { -3, -2, 1 }, 600000L)]
    [DataRow(new[] { 0, 0, 5 }, 0L)]
    [DataRow(new[] { 5, 0, 0, 0 }, 0L)]
    [DataRow(new[] { 2, 2, 2, 2 }, 400000L)]
    [DataRow(new[] { 1, 5, 2, 4, 3 }, 2000000L)]
    [DataRow(new[] { -1, -5, -2, -4, -3 }, 2000000L)]
    [DataRow(new[] { -10, 1, 2, 9 }, 9000000L)]
    [DataRow(new[] { 10, -9, 8, -7 }, 9000000L)]
    [DataRow(new[] { 7, 7, 1 }, 4900000L)]
    [DataRow(new[] { 1, 7, 7 }, 4900000L)]
    [DataRow(new[] { 100000, 0, 0 }, 0L)]
    [DataRow(new[] { 100000, 100000, 0 }, 1000000000000000L)]
    [DataRow(new[] { -100000, -100000, -100000 }, 1000000000000000L)]
    [DataRow(new[] { 100000, -100000, 1, 2, 3 }, 1000000000000000L)]
    [DataRow(new[] { 6, 1, 1, 1, 1, 5 }, 3000000L)]
    public void MaxProduct_WithInputNums_ReturnsMaximumProductAfterOneReplacement(int[] nums, long expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.MaxProduct(nums);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
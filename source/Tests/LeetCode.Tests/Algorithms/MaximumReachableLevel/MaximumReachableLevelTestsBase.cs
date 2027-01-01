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

using LeetCode.Algorithms.MaximumReachableLevel;

namespace LeetCode.Tests.Algorithms.MaximumReachableLevel;

public abstract class MaximumReachableLevelTestsBase
{
    [TestMethod]
    [DataRow(68, 2, 5, 9, 71)]
    [DataRow(70, 2, 5, 12, 72)]
    [DataRow(1, 1, 1, 1, 2)]
    [DataRow(1, 1, 1, 1000, 100)]
    [DataRow(1, 100, 100, 99, 1)]
    [DataRow(1, 100, 100, 1000, 11)]
    [DataRow(1, 1, 100, 69, 70)]
    [DataRow(1, 1, 100, 168, 70)]
    [DataRow(1, 1, 100, 169, 71)]
    [DataRow(1, 10, 20, 1000, 85)]
    [DataRow(30, 25, 50, 999, 69)]
    [DataRow(30, 25, 50, 1000, 70)]
    [DataRow(50, 5, 10, 250, 85)]
    [DataRow(60, 7, 13, 100, 72)]
    [DataRow(69, 3, 7, 2, 69)]
    [DataRow(69, 3, 7, 3, 70)]
    [DataRow(69, 3, 7, 9, 70)]
    [DataRow(69, 3, 7, 10, 71)]
    [DataRow(70, 1, 10, 9, 70)]
    [DataRow(70, 1, 10, 299, 99)]
    [DataRow(70, 1, 10, 300, 100)]
    [DataRow(70, 1, 10, 1000, 100)]
    [DataRow(99, 1, 1, 1, 100)]
    [DataRow(99, 1, 100, 99, 99)]
    [DataRow(99, 1, 100, 100, 100)]
    [DataRow(100, 1, 1, 1000, 100)]
    public void MaxLevel_WithLevelRatesAndTime_ReturnsMaximumReachableLevel(int x, int fastRate, int slowRate, int t, int expectedResult)
    {
        // Arrange
        var solution = GetSolution();

        // Act
        var actualResult = solution.MaxLevel(x, fastRate, slowRate, t);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    protected abstract IMaximumReachableLevel GetSolution();
}
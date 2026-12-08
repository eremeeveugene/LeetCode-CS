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

using LeetCode.Algorithms.TimeNeededToReceiveCandy;

namespace LeetCode.Tests.Algorithms.TimeNeededToReceiveCandy;

public abstract class TimeNeededToReceiveCandyTestsBase<T> where T : ITimeNeededToReceiveCandy, new()
{
    [TestMethod]
    [DataRow(9, 15, 5)]
    [DataRow(6, 16, 5)]
    [DataRow(7, 3, 0)]
    [DataRow(0, 0, 0)]
    [DataRow(100, 0, 0)]
    [DataRow(50, 0, 0)]
    [DataRow(0, 11, 0)]
    [DataRow(0, 12, 5)]
    [DataRow(0, 23, 5)]
    [DataRow(0, 24, 10)]
    [DataRow(0, 100, 40)]
    [DataRow(4, 7, 0)]
    [DataRow(4, 8, 5)]
    [DataRow(4, 19, 5)]
    [DataRow(4, 20, 10)]
    [DataRow(100, 7, 0)]
    [DataRow(100, 8, 5)]
    [DataRow(100, 99, 60)]
    [DataRow(100, 100, 60)]
    [DataRow(1, 10, 0)]
    [DataRow(1, 11, 5)]
    [DataRow(2, 9, 0)]
    [DataRow(2, 10, 5)]
    [DataRow(3, 8, 0)]
    [DataRow(3, 9, 5)]
    [DataRow(5, 15, 5)]
    [DataRow(5, 19, 10)]
    [DataRow(8, 15, 5)]
    [DataRow(8, 16, 10)]
    [DataRow(12, 30, 15)]
    [DataRow(11, 40, 20)]
    public void CandyDistribution_WithNumAdultsAndNumChildren_ReturnsTimeBobReceivesCandy(int numAdults, int numChildren, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.CandyDistribution(numAdults, numChildren);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
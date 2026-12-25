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

using LeetCode.Algorithms.BulbSwitcher2;

namespace LeetCode.Tests.Algorithms.BulbSwitcher2;

public abstract class BulbSwitcher2TestsBase<T> where T : IBulbSwitcher2, new()
{
    [TestMethod]
    [DataRow(1, 1, 2)]
    [DataRow(2, 1, 3)]
    [DataRow(3, 1, 4)]
    [DataRow(1, 0, 1)]
    [DataRow(2, 0, 1)]
    [DataRow(3, 0, 1)]
    [DataRow(1000, 0, 1)]
    [DataRow(1, 2, 2)]
    [DataRow(1, 3, 2)]
    [DataRow(1, 1000, 2)]
    [DataRow(2, 2, 4)]
    [DataRow(2, 3, 4)]
    [DataRow(2, 1000, 4)]
    [DataRow(3, 2, 7)]
    [DataRow(3, 3, 8)]
    [DataRow(3, 4, 8)]
    [DataRow(3, 1000, 8)]
    [DataRow(4, 1, 4)]
    [DataRow(4, 2, 7)]
    [DataRow(4, 3, 8)]
    [DataRow(6, 2, 7)]
    [DataRow(7, 5, 8)]
    [DataRow(1000, 1, 4)]
    [DataRow(1000, 2, 7)]
    [DataRow(1000, 1000, 8)]
    public void FlipLights_WithInputNAndPresses_ReturnsNumberOfPossibleStates(int n, int presses, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.FlipLights(n, presses);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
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

using LeetCode.Algorithms.BulbSwitcher;

namespace LeetCode.Tests.Algorithms.BulbSwitcher;

public abstract class BulbSwitcherTestsBase<T> where T : IBulbSwitcher, new()
{
    [TestMethod]
    [DataRow(3, 1)]
    [DataRow(0, 0)]
    [DataRow(1, 1)]
    [DataRow(2, 1)]
    [DataRow(4, 2)]
    [DataRow(5, 2)]
    [DataRow(8, 2)]
    [DataRow(9, 3)]
    [DataRow(10, 3)]
    [DataRow(15, 3)]
    [DataRow(16, 4)]
    [DataRow(24, 4)]
    [DataRow(25, 5)]
    [DataRow(35, 5)]
    [DataRow(36, 6)]
    [DataRow(99, 9)]
    [DataRow(100, 10)]
    [DataRow(9999, 99)]
    [DataRow(10000, 100)]
    [DataRow(999999, 999)]
    [DataRow(1000000, 1000)]
    [DataRow(999950883, 31621)]
    [DataRow(999950884, 31622)]
    [DataRow(1000000000, 31622)]
    public void BulbSwitch_WithInputN_ReturnsNumberOfBulbsThatAreOn(int n, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.BulbSwitch(n);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
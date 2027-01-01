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

public abstract class FirstBadVersionTestsBase
{
    [TestMethod]
    [DataRow(5, 4, 4)]
    [DataRow(1, 1, 1)]
    [DataRow(2, 1, 1)]
    [DataRow(2, 2, 2)]
    [DataRow(3, 1, 1)]
    [DataRow(3, 2, 2)]
    [DataRow(3, 3, 3)]
    [DataRow(4, 1, 1)]
    [DataRow(4, 4, 4)]
    [DataRow(5, 1, 1)]
    [DataRow(5, 3, 3)]
    [DataRow(5, 5, 5)]
    [DataRow(10, 1, 1)]
    [DataRow(10, 6, 6)]
    [DataRow(10, 10, 10)]
    [DataRow(100, 37, 37)]
    [DataRow(1000, 999, 999)]
    [DataRow(65536, 65535, 65535)]
    [DataRow(1000000, 500000, 500000)]
    [DataRow(2126753390, 1702766719, 1702766719)]
    [DataRow(2147483647, 1, 1)]
    [DataRow(2147483647, 1073741824, 1073741824)]
    [DataRow(2147483647, 2147483646, 2147483646)]
    [DataRow(2147483647, 2147483647, 2147483647)]
    public void FirstBadVersion_WithVersionCountAndBadVersion_ReturnsFirstBadVersion(int n, int badVersion, int expectedResult)
    {
        // Arrange
        var solution = GetSolution(badVersion);

        // Act
        var actualResult = solution.FirstBadVersion(n);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    protected abstract IFirstBadVersion GetSolution(int badVersion);
}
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

using LeetCode.Algorithms.Base7;

namespace LeetCode.Tests.Algorithms.Base7;

public abstract class Base7TestsBase<T> where T : IBase7, new()
{
    [TestMethod]
    [DataRow(100, "202")]
    [DataRow(-7, "-10")]
    [DataRow(0, "0")]
    [DataRow(1, "1")]
    [DataRow(-1, "-1")]
    [DataRow(6, "6")]
    [DataRow(-6, "-6")]
    [DataRow(7, "10")]
    [DataRow(8, "11")]
    [DataRow(13, "16")]
    [DataRow(14, "20")]
    [DataRow(48, "66")]
    [DataRow(49, "100")]
    [DataRow(-49, "-100")]
    [DataRow(50, "101")]
    [DataRow(-100, "-202")]
    [DataRow(342, "666")]
    [DataRow(343, "1000")]
    [DataRow(-343, "-1000")]
    [DataRow(2400, "6666")]
    [DataRow(2401, "10000")]
    [DataRow(12345, "50664")]
    [DataRow(-12345, "-50664")]
    [DataRow(1000000, "11333311")]
    [DataRow(5764800, "66666666")]
    [DataRow(5764801, "100000000")]
    [DataRow(-5764801, "-100000000")]
    [DataRow(9999999, "150666342")]
    [DataRow(10000000, "150666343")]
    [DataRow(-10000000, "-150666343")]
    public void ConvertToBase7_WithInputNum_ReturnsBase7Representation(int num, string expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.ConvertToBase7(num);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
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

using LeetCode.Algorithms.FindTheMirrorException;

namespace LeetCode.Tests.Algorithms.FindTheMirrorException;

public abstract class FindTheMirrorExceptionTestsBase<T> where T : IFindTheMirrorException, new()
{
    [TestMethod]
    [DataRow(new[] { 19, 18, 18, 18, 91 }, 18)]
    [DataRow(new[] { 7 }, -1)]
    [DataRow(new[] { 18 }, 18)]
    [DataRow(new[] { 10 }, 10)]
    [DataRow(new[] { 10, 1 }, -1)]
    [DataRow(new[] { 100 }, 100)]
    [DataRow(new[] { 100, 1 }, -1)]
    [DataRow(new[] { 100, 1, 10 }, -1)]
    [DataRow(new[] { 12, 21 }, -1)]
    [DataRow(new[] { 12, 21, 13 }, 13)]
    [DataRow(new[] { 1, 2, 3, 4, 5 }, -1)]
    [DataRow(new[] { 11, 22, 33 }, -1)]
    [DataRow(new[] { 45, 54, 99, 99 }, -1)]
    [DataRow(new[] { 45, 54, 46 }, 46)]
    [DataRow(new[] { 20, 2 }, -1)]
    [DataRow(new[] { 20 }, 20)]
    [DataRow(new[] { 30, 3, 5, 50 }, -1)]
    [DataRow(new[] { 30, 3, 5, 50, 67 }, 67)]
    [DataRow(new[] { 67, 67, 67 }, 67)]
    [DataRow(new[] { 9, 9, 9 }, -1)]
    [DataRow(new[] { 13, 31, 14, 41, 15, 51 }, -1)]
    [DataRow(new[] { 13, 31, 14, 41, 15, 51, 16 }, 16)]
    [DataRow(new[] { 91, 19, 90, 9 }, -1)]
    [DataRow(new[] { 98, 89, 97 }, 97)]
    [DataRow(new[] { 1, 100, 82 }, 82)]
    public void FindMirrorException_WithInputNums_ReturnsMirrorException(int[] nums, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.FindMirrorException(nums);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
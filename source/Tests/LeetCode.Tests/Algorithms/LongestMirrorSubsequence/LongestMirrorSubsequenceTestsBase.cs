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

using LeetCode.Algorithms.LongestMirrorSubsequence;

namespace LeetCode.Tests.Algorithms.LongestMirrorSubsequence;

public abstract class LongestMirrorSubsequenceTestsBase<T> where T : ILongestMirrorSubsequence, new()
{
    [TestMethod]
    [DataRow(new[] { 4, -5, 9, 2, 3, -4 }, 5)]
    [DataRow(new[] { 1, 2, 1, 2 }, 4)]
    [DataRow(new[] { 1, 2, 3 }, 1)]
    [DataRow(new[] { 7 }, 1)]
    [DataRow(new[] { -20 }, 1)]
    [DataRow(new[] { 0 }, 1)]
    [DataRow(new[] { 5, 5 }, 2)]
    [DataRow(new[] { 5, 6 }, 1)]
    [DataRow(new[] { 1, -1 }, 1)]
    [DataRow(new[] { 0, 0, 0 }, 3)]
    [DataRow(new[] { 3, 1, 2 }, 1)]
    [DataRow(new[] { 1, 1, 1, 1, 1 }, 5)]
    [DataRow(new[] { 20, -20, 20, -20 }, 4)]
    [DataRow(new[] { 2, 1, 1, 2 }, 4)]
    [DataRow(new[] { 1, 3, 2, 2 }, 4)]
    [DataRow(new[] { 10, -10, 0, 10, -10 }, 5)]
    [DataRow(new[] { 1, 2, 4, 8, 16 }, 1)]
    [DataRow(new[] { 1, 2, 3, 4, 5, 6 }, 1)]
    [DataRow(new[] { -1, -2, -3, -1, -2, -3 }, 6)]
    [DataRow(new[] { 5, -3, 2, 0, 7, -7, 1, 4 }, 7)]
    [DataRow(new[] { 20, 19, 18, 17, 1, 2, 3, 4 }, 1)]
    [DataRow(new[] { -20, 1, 2, 3, -20 }, 3)]
    [DataRow(new[] { 0, -11, 5, -17, -16, 14, -14, 3, 17, -17, 12, -7 }, 10)]
    [DataRow(new[] { -18, -15, 7, 6, -16, -5, -15, 15, 7, -17, 16, -13, -6, 20, 20 }, 11)]
    [DataRow(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, -20, -19, -18, -17, -16, -15, -14, -13, -12, -11 }, 24)]
    [DataRow(
        new[]
        {
            1,
            2,
            3,
            4,
            5,
            6,
            7,
            8,
            9,
            10,
            11,
            12,
            13,
            14,
            15,
            16,
            17,
            18,
            19,
            20,
            -20,
            -19,
            -18,
            -17,
            -16,
            -15,
            -14,
            -13,
            -12,
            -11,
            -10,
            -9,
            -8,
            -7,
            -6,
            -5,
            -4,
            -3,
            -2,
            -1
        },
        26)]
    [DataRow(
        new[]
        {
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20,
            20
        },
        50)]
    [DataRow(
        new[]
        {
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20,
            20,
            -20
        },
        49)]
    [DataRow(
        new[]
        {
            20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20,
            -20
        },
        49)]
    [DataRow(
        new[]
        {
            17,
            -17,
            16,
            17,
            5,
            -17,
            -6,
            -18,
            15,
            -12,
            -2,
            6,
            -11,
            14,
            -13,
            16,
            -1,
            15,
            -9,
            -14,
            17,
            16,
            20,
            -8,
            3,
            -14,
            15,
            -16,
            16,
            -17,
            19,
            -7,
            11,
            14,
            7,
            0,
            9,
            17,
            9,
            3,
            -1,
            -5,
            -9,
            -5,
            -15,
            16,
            -1,
            13,
            11,
            1
        },
        48)]
    public void LongestMirrorSubsequence_WithInputNums_ReturnsLongestMirrorSubsequenceLength(int[] nums, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.LongestMirrorSubsequence(nums);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
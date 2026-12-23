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

using LeetCode.Algorithms.TotalCharacterScore;

namespace LeetCode.Tests.Algorithms.TotalCharacterScore;

public abstract class TotalCharacterScoreTestsBase<T> where T : ITotalCharacterScore, new()
{
    [TestMethod]
    [DataRow("aabbc", "abc", new[] { 2, 1, 3 }, 4)]
    [DataRow("aba", "abc", new[] { 1, 2, 5 }, 2)]
    [DataRow("leetcode", "etc", new[] { 2, 1, 2 }, 4)]
    [DataRow("a", "a", new[] { 1 }, 1)]
    [DataRow("a", "b", new[] { 1 }, 0)]
    [DataRow("aaaa", "a", new[] { 2 }, 2)]
    [DataRow("aaaa", "a", new[] { 100 }, 4)]
    [DataRow("abc", "def", new[] { 1, 1, 1 }, 0)]
    [DataRow("zzz", "z", new[] { 3 }, 3)]
    [DataRow("az", "za", new[] { 1, 1 }, 2)]
    [DataRow("banana", "abn", new[] { 2, 1, 1 }, 4)]
    [DataRow("mississippi", "ips", new[] { 3, 1, 2 }, 6)]
    [DataRow("mississippi", "m", new[] { 5 }, 1)]
    [DataRow("programming", "gmr", new[] { 1, 1, 1 }, 3)]
    [DataRow("programming", "gmr", new[] { 2, 2, 2 }, 6)]
    [DataRow("abcabcabc", "cba", new[] { 1, 2, 3 }, 6)]
    [DataRow(
        "abcdefghijklmnopqrstuvwxyz",
        "abcdefghijklmnopqrstuvwxyz",
        new[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        26)]
    [DataRow("aabbccddee", "edcba", new[] { 1, 1, 1, 1, 1 }, 5)]
    [DataRow("hello", "l", new[] { 1 }, 1)]
    [DataRow("hello", "lo", new[] { 2, 1 }, 3)]
    [DataRow("balloon", "lonab", new[] { 1, 2, 1, 1, 1 }, 6)]
    [DataRow("qqqqqwww", "wq", new[] { 2, 4 }, 6)]
    [DataRow("xyxyx", "yz", new[] { 3, 1 }, 2)]
    public void CalculateScore_WithInputWordCharsAndLimits_ReturnsTotalScore(string word, string chars, int[] limits, int expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.CalculateScore(word, chars, limits);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
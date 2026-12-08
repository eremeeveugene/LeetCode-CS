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

using LeetCode.Algorithms.ResultingStringAfterAdjacentRemovals;

namespace LeetCode.Tests.Algorithms.ResultingStringAfterAdjacentRemovals;

public abstract class ResultingStringAfterAdjacentRemovalsTestsBase<T> where T : IResultingStringAfterAdjacentRemovals, new()
{
    [TestMethod]
    [DataRow("abc", "c")]
    [DataRow("adcb", "")]
    [DataRow("zadb", "db")]
    [DataRow("a", "a")]
    [DataRow("ab", "")]
    [DataRow("ba", "")]
    [DataRow("az", "")]
    [DataRow("za", "")]
    [DataRow("aa", "aa")]
    [DataRow("ac", "ac")]
    [DataRow("aaa", "aaa")]
    [DataRow("abab", "")]
    [DataRow("abcde", "e")]
    [DataRow("aza", "a")]
    [DataRow("zaz", "z")]
    [DataRow("acb", "a")]
    [DataRow("bca", "a")]
    [DataRow("xyz", "z")]
    [DataRow("yzab", "")]
    [DataRow("aceg", "aceg")]
    [DataRow("qwerty", "qwerty")]
    [DataRow("abba", "")]
    [DataRow("aabb", "")]
    [DataRow("zzaa", "")]
    [DataRow("hello", "hello")]
    [DataRow("acdb", "")]
    [DataRow("kjihgf", "")]
    [DataRow("abzy", "")]
    [DataRow("cab", "c")]
    [DataRow("zyxa", "xa")]
    [DataRow("leetcode", "leetco")]
    public void ResultingString_WithInputString_ReturnsStringAfterAdjacentRemovals(string s, string expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.ResultingString(s);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
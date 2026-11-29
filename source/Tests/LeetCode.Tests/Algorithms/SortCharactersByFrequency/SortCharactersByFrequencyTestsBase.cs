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

using LeetCode.Algorithms.SortCharactersByFrequency;

namespace LeetCode.Tests.Algorithms.SortCharactersByFrequency;

public abstract class SortCharactersByFrequencyTestsBase<T> where T : ISortCharactersByFrequency, new()
{
    [TestMethod]
    [DataRow("tree", "eert")]
    [DataRow("cccaaa", "aaaccc")]
    [DataRow("Aabb", "bbAa")]
    [DataRow("a", "a")]
    [DataRow("z", "z")]
    [DataRow("7", "7")]
    [DataRow("aaaa", "aaaa")]
    [DataRow("ab", "ab")]
    [DataRow("ba", "ab")]
    [DataRow("abc", "abc")]
    [DataRow("cba", "abc")]
    [DataRow("aA", "Aa")]
    [DataRow("a1", "1a")]
    [DataRow("abab", "aabb")]
    [DataRow("abbccc", "cccbba")]
    [DataRow("cccbba", "cccbba")]
    [DataRow("hello", "lleho")]
    [DataRow("banana", "aaannb")]
    [DataRow("mississippi", "iiiissssppm")]
    [DataRow("112233", "112233")]
    [DataRow("3322111", "1112233")]
    [DataRow("2a554442", "4442255a")]
    [DataRow("loveleetcode", "eeeelloocdtv")]
    [DataRow("ZzZzZ", "ZZZzz")]
    [DataRow("Programming", "ggmmrrPaino")]
    public void FrequencySort_WithInputString_ReturnsStringSortedByDecreasingFrequency(string s, string expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.FrequencySort(s);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
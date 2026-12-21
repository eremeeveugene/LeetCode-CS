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

using LeetCode.Algorithms.BackspaceStringCompare;

namespace LeetCode.Tests.Algorithms.BackspaceStringCompare;

public abstract class BackspaceStringCompareTestsBase<T> where T : IBackspaceStringCompare, new()
{
    [TestMethod]
    [DataRow("ab#c", "ad#c", true)]
    [DataRow("ab##", "c#d#", true)]
    [DataRow("a#c", "b", false)]
    [DataRow("a##c", "#a#c", true)]
    [DataRow("y#fo##f", "y#f#o##f", true)]
    [DataRow("a", "a", true)]
    [DataRow("a", "b", false)]
    [DataRow("#", "#", true)]
    [DataRow("###", "a##", true)]
    [DataRow("a#", "b#", true)]
    [DataRow("abc", "abc", true)]
    [DataRow("abc", "abd", false)]
    [DataRow("abc", "ab", false)]
    [DataRow("ab", "abc", false)]
    [DataRow("bxj##tw", "bxo#j##tw", true)]
    [DataRow("bxj##tw", "bxj###tw", false)]
    [DataRow("nzp#o#g", "b#nzp#o#g", true)]
    [DataRow("a##b", "b", true)]
    [DataRow("xywrrmp", "xywrrmu#p", true)]
    [DataRow("ab#", "a", true)]
    [DataRow("a#b#c#", "d#", true)]
    [DataRow("abc#d", "abzz##d", true)]
    [DataRow("e##e#o##oyof##q", "e##e#fq##o##oyof##q", true)]
    [DataRow("aaa###a", "aaaa###a", false)]
    [DataRow("c#a", "ba#a", false)]
    public void BackspaceCompare_WithInputStrings_ReturnsWhetherTypedTextsAreEqual(string s, string t, bool expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.BackspaceCompare(s, t);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
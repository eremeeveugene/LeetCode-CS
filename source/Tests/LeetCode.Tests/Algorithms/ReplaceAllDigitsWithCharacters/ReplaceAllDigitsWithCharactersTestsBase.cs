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

using LeetCode.Algorithms.ReplaceAllDigitsWithCharacters;

namespace LeetCode.Tests.Algorithms.ReplaceAllDigitsWithCharacters;

public abstract class ReplaceAllDigitsWithCharactersTestsBase<T> where T : IReplaceAllDigitsWithCharacters, new()
{
    [TestMethod]
    [DataRow("a1c1e1", "abcdef")]
    [DataRow("a1b2c3d4e", "abbdcfdhe")]
    [DataRow("a", "a")]
    [DataRow("z", "z")]
    [DataRow("a0", "aa")]
    [DataRow("a9", "aj")]
    [DataRow("x0", "xx")]
    [DataRow("q9", "qz")]
    [DataRow("z0", "zz")]
    [DataRow("y1", "yz")]
    [DataRow("a5", "af")]
    [DataRow("a1d2", "abdf")]
    [DataRow("m3n", "mpn")]
    [DataRow("a0b0c0", "aabbcc")]
    [DataRow("a9b9c9", "ajbkcl")]
    [DataRow("k1k2k3k4", "klkmknko")]
    [DataRow("z0y1x2w3", "zzyzxzwz")]
    [DataRow("h4e7l0l3o", "hlelllloo")]
    [DataRow("p1q2r3s4t5", "pqqsruswty")]
    [DataRow("c2o5d1e", "ceotdee")]
    [DataRow("b8b7b6b5b4", "bjbibhbgbf")]
    [DataRow("a0a1a2a3a4a5a6a7a8a9", "aaabacadaeafagahaiaj")]
    [DataRow("v4w3x2y1z", "vzwzxzyzz")]
    public void ReplaceDigits_WithInputS_ReturnsReplacedString(string s, string expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.ReplaceDigits(s);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
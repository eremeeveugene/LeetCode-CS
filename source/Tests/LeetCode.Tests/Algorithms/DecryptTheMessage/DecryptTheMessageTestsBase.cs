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

using LeetCode.Algorithms.DecryptTheMessage;

namespace LeetCode.Tests.Algorithms.DecryptTheMessage;

public abstract class DecryptTheMessageTestsBase<T> where T : IDecryptTheMessage, new()
{
    [TestMethod]
    [DataRow("abc#1", "zab")]
    [DataRow("az#2 bcd#27", "yx abc")]
    [DataRow("a#1", "z")]
    [DataRow("z#1", "y")]
    [DataRow("a#26", "a")]
    [DataRow("a#25", "b")]
    [DataRow("abc#26", "abc")]
    [DataRow("xyz#52", "xyz")]
    [DataRow("hello#13", "uryyb")]
    [DataRow("uryyb#13 jbeyq#13", "hello world")]
    [DataRow("b#1000000000", "p")]
    [DataRow("abcdefghijklmnopqrstuvwxyz#1", "zabcdefghijklmnopqrstuvwxy")]
    [DataRow("abcdefghijklmnopqrstuvwxyz#25", "bcdefghijklmnopqrstuvwxyza")]
    [DataRow("z#1000000000", "n")]
    [DataRow("khoor#3 zruog#3", "hello world")]
    [DataRow("a#1 b#2 c#3", "z z z")]
    [DataRow("zzz#9", "qqq")]
    [DataRow("leetcode#7 rocks#100", "exxmvhwx vsgow")]
    [DataRow("m#12 n#13 o#14", "a a a")]
    [DataRow("ifmmp#1", "hello")]
    [DataRow("a#999999999", "p")]
    [DataRow("dwwdfn#3 dw#3 gdzq#3", "attack at dawn")]
    [DataRow("qwerty#123456789", "pvdqsx")]
    [DataRow("aaa#27 zzz#53", "zzz yyy")]
    public void DecryptMessage_WithInputString_ReturnsDecryptedMessage(string s, string expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.DecryptMessage(s);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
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

using LeetCode.Algorithms.XOfAKindInADeckOfCards;

namespace LeetCode.Tests.Algorithms.XOfAKindInADeckOfCards;

public abstract class XOfAKindInADeckOfCardsTestsBase<T> where T : IXOfAKindInADeckOfCards, new()
{
    [TestMethod]
    [DataRow(new[] { 1, 2, 3, 4, 4, 3, 2, 1 }, true)]
    [DataRow(new[] { 1, 1, 1, 2, 2, 2, 3, 3 }, false)]
    [DataRow(new[] { 1 }, false)]
    [DataRow(new[] { 0 }, false)]
    [DataRow(new[] { 9999 }, false)]
    [DataRow(new[] { 1, 1 }, true)]
    [DataRow(new[] { 0, 0 }, true)]
    [DataRow(new[] { 9999, 9999 }, true)]
    [DataRow(new[] { 1, 2 }, false)]
    [DataRow(new[] { 0, 9999 }, false)]
    [DataRow(new[] { 1, 1, 1 }, true)]
    [DataRow(new[] { 1, 1, 2 }, false)]
    [DataRow(new[] { 1, 1, 2, 2 }, true)]
    [DataRow(new[] { 1, 2, 1, 2 }, true)]
    [DataRow(new[] { 1, 1, 2, 2, 2, 2 }, true)]
    [DataRow(new[] { 1, 1, 1, 2, 2, 2, 2, 2, 2 }, true)]
    [DataRow(new[] { 1, 1, 2, 2, 2 }, false)]
    [DataRow(new[] { 1, 1, 1, 1, 2, 2, 2, 2, 2, 2 }, true)]
    [DataRow(new[] { 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 3, 3, 3 }, false)]
    [DataRow(new[] { 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2, 2 }, true)]
    [DataRow(new[] { 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2 }, true)]
    [DataRow(new[] { 0, 0, 0, 0, 1 }, false)]
    [DataRow(new[] { 5, 5, 5, 5, 5 }, true)]
    [DataRow(new[] { 3, 3, 3, 3, 3, 3, 7, 7, 7, 7 }, true)]
    [DataRow(new[] { 3, 3, 3, 3, 3, 3, 7, 7, 7, 7, 7 }, false)]
    [DataRow(new[] { 4, 4, 4, 6, 6, 6, 8, 8, 8 }, true)]
    public void HasGroupsSizeX_WithInputDeck_ReturnsWhetherDeckCanBePartitioned(int[] deck, bool expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.HasGroupsSizeX(deck);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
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

using LeetCode.Core.Models;

namespace LeetCode.Core.Tests.Models;

[TestClass]
public sealed class NestedIntegerTests
{
    [TestMethod]
    public void Constructor_WithInteger_HoldsSingleInteger()
    {
        // Arrange
        const int value = 5;

        // Act
        var nestedInteger = new NestedInteger(value);

        // Assert
        Assert.IsTrue(nestedInteger.IsInteger());
        Assert.AreEqual(value, nestedInteger.GetInteger());
        Assert.IsEmpty(nestedInteger.GetList());
    }

    [TestMethod]
    public void Constructor_WithList_HoldsNestedList()
    {
        // Arrange
        IList<NestedInteger> list = [new(1), new(2)];

        // Act
        var nestedInteger = new NestedInteger(list);

        // Assert
        Assert.IsFalse(nestedInteger.IsInteger());
        Assert.AreEqual(0, nestedInteger.GetInteger());
        Assert.AreSequenceEqual(list, nestedInteger.GetList());
    }
}
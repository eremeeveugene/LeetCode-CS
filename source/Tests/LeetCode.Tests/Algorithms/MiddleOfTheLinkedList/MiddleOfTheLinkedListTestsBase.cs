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

using LeetCode.Algorithms.MiddleOfTheLinkedList;
using LeetCode.Core.Models;
using LeetCode.Tests.Base.Extensions;

namespace LeetCode.Tests.Algorithms.MiddleOfTheLinkedList;

public abstract class MiddleOfTheLinkedListTestsBase<T> where T : IMiddleOfTheLinkedList, new()
{
    [TestMethod]
    [DataRow(new[] { 1, 2, 3, 4, 5 }, new[] { 3, 4, 5 })]
    [DataRow(new[] { 1, 2, 3, 4, 5, 6 }, new[] { 4, 5, 6 })]
    [DataRow(new[] { 1 }, new[] { 1 })]
    [DataRow(new[] { 1, 2 }, new[] { 2 })]
    [DataRow(new[] { 1, 2, 3 }, new[] { 2, 3 })]
    [DataRow(new[] { 1, 2, 3, 4 }, new[] { 3, 4 })]
    [DataRow(new[] { 100 }, new[] { 100 })]
    [DataRow(new[] { 100, 1 }, new[] { 1 })]
    [DataRow(new[] { 5, 5, 5 }, new[] { 5, 5 })]
    [DataRow(new[] { 7, 7, 7, 7 }, new[] { 7, 7 })]
    [DataRow(new[] { 9, 8, 7, 6, 5 }, new[] { 7, 6, 5 })]
    [DataRow(new[] { 10, 20, 30, 40, 50, 60 }, new[] { 40, 50, 60 })]
    [DataRow(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { 4, 5, 6, 7 })]
    [DataRow(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, new[] { 5, 6, 7, 8 })]
    [DataRow(new[] { 3, 1, 4, 1, 5, 9, 2, 6, 5 }, new[] { 5, 9, 2, 6, 5 })]
    [DataRow(new[] { 2, 7, 1, 8, 2, 8, 1, 8, 2, 8 }, new[] { 8, 1, 8, 2, 8 })]
    [DataRow(new[] { 42, 17, 99 }, new[] { 17, 99 })]
    [DataRow(new[] { 11, 22, 33, 44, 55, 66, 77, 88, 99 }, new[] { 55, 66, 77, 88, 99 })]
    [DataRow(new[] { 4, 3, 2, 1 }, new[] { 2, 1 })]
    [DataRow(new[] { 50, 60, 70, 80, 90, 100 }, new[] { 80, 90, 100 })]
    [DataRow(new[] { 1, 100, 1, 100, 1 }, new[] { 1, 100, 1 })]
    [DataRow(new[] { 12, 34, 56, 78, 90, 21, 43 }, new[] { 78, 90, 21, 43 })]
    public void MiddleNode_WithHeadArray_ReturnsMiddleNode(int[] headArray, int[] expectedResultArray)
    {
        // Arrange
        var head = ListNode.ToListNodeOrThrow(headArray);
        var expectedResult = ListNode.ToListNode(expectedResultArray);

        var solution = new T();

        // Act
        var actualResult = solution.MiddleNode(head);

        // Assert
        ListNodeAssert.AreEqual(expectedResult, actualResult);
    }
}
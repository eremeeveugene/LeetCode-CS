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

using LeetCode.Algorithms.SerializeAndDeserializeBST;
using LeetCode.Core.Models;
using LeetCode.Tests.Base.Extensions;

namespace LeetCode.Tests.Algorithms.SerializeAndDeserializeBST;

public abstract class SerializeAndDeserializeBSTTestsBase<T> where T : ISerializeAndDeserializeBST, new()
{
    [TestMethod]
    [DynamicData(nameof(GetTestData))]
    public void SerializeAndDeserialize_WithRoot_ReturnsOriginalTree(int?[] rootArray)
    {
        // Arrange
        var root = TreeNode.ToTreeNode(rootArray);
        var expectedResult = TreeNode.ToTreeNode(rootArray);

        var solution = new T();

        var data = solution.Serialize(root);

        // Act
        var actualResult = solution.Deserialize(data);

        // Assert
        TreeNodeAssert.AreEqual(expectedResult, actualResult);
    }

    private static IEnumerable<object[]> GetTestData()
    {
        yield return [new int?[] { 2, 1, 3 }];

        yield return [Array.Empty<int?>()];

        yield return [new int?[] { 1 }];

        yield return [new int?[] { 0 }];

        yield return [new int?[] { 10000 }];

        yield return [new int?[] { 0, null, 10000 }];

        yield return [new int?[] { 10000, 0 }];

        yield return [new int?[] { 1, 0 }];

        yield return [new int?[] { 1, null, 2 }];

        yield return [new int?[] { 9999, 9998, 10000 }];

        yield return [new int?[] { 5, 3, 8, 1, 4, 7, 9 }];

        yield return [new int?[] { 1, null, 2, null, 3, null, 4, null, 5 }];

        yield return [new int?[] { 5, 4, null, 3, null, 2, null, 1 }];

        yield return [new int?[] { 8, 3, 10, 1, 6, null, 14, null, null, 4, 7, 13 }];

        yield return [new int?[] { 3, 1, 4, null, 2 }];

        yield return [new int?[] { 5, 2, null, 1, 3 }];

        yield return [new int?[] { 1, null, 3, 2 }];

        yield return [new int?[] { 10, 5, 15, 3, 7, null, 18 }];

        yield return [new int?[] { 6, 2, 8, 0, 4, 7, 9, null, null, 3, 5 }];

        yield return [new int?[] { 7, 3, null, 1, 5, null, 2, 4, 6 }];

        yield return [new int?[] { 20, 10, 30, 5, 15, 25, 35, 1, null, 12, null, null, 27, null, 40 }];

        yield return [new int?[] { 41, 20, 65, 11, 29, 50, 91, null, null, null, 32, null, null, 72, 99 }];

        yield return [new int?[] { 12, 5, 18, 2, 9, 15, 19, null, null, null, null, 13, 17 }];

        yield return [new int?[] { 1234, 567, 8910, 89, 1000, 5000, 9999 }];

        yield return [new int?[] { 100, 50, 150, 25, 75, 125, 175, 10, 30, 60, 90, 110, 130, 160, 190 }];
    }
}
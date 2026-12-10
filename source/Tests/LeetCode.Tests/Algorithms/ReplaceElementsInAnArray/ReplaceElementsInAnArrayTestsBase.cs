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

using LeetCode.Algorithms.ReplaceElementsInAnArray;

namespace LeetCode.Tests.Algorithms.ReplaceElementsInAnArray;

public abstract class ReplaceElementsInAnArrayTestsBase<T> where T : IReplaceElementsInAnArray, new()
{
    [TestMethod]
    [DynamicData(nameof(GetTestData))]
    public void ArrayChange_WithNumsAndOperations_ReturnsArrayAfterAllOperations(int[] nums, int[][] operations, int[] expectedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.ArrayChange(nums, operations);

        // Assert
        Assert.AreSequenceEqual(expectedResult, actualResult);
    }

    private static IEnumerable<object[]> GetTestData()
    {
        yield return [new[] { 1, 2, 4, 6 }, new[] { new[] { 1, 3 }, new[] { 4, 7 }, new[] { 6, 1 } }, new[] { 3, 2, 7, 1 }];

        yield return [new[] { 1, 2 }, new[] { new[] { 1, 3 }, new[] { 2, 1 }, new[] { 3, 2 } }, new[] { 2, 1 }];

        yield return [new[] { 5 }, new[] { new[] { 5, 10 } }, new[] { 10 }];

        yield return [new[] { 5 }, new[] { new[] { 5, 10 }, new[] { 10, 5 } }, new[] { 5 }];

        yield return [new[] { 1, 2, 3 }, new[] { new[] { 1, 4 }, new[] { 4, 5 }, new[] { 5, 6 } }, new[] { 6, 2, 3 }];

        yield return [new[] { 1, 2, 3 }, new[] { new[] { 3, 1000000 } }, new[] { 1, 2, 1000000 }];

        yield return [new[] { 1000000 }, new[] { new[] { 1000000, 1 } }, new[] { 1 }];

        yield return
        [
            new[] { 1, 2, 3, 4, 5 },
            new[] { new[] { 1, 6 }, new[] { 2, 7 }, new[] { 3, 8 }, new[] { 4, 9 }, new[] { 5, 10 } },
            new[] { 6, 7, 8, 9, 10 }
        ];

        yield return [new[] { 1, 2, 3 }, new[] { new[] { 1, 4 }, new[] { 2, 1 }, new[] { 3, 2 }, new[] { 4, 3 } }, new[] { 3, 1, 2 }];

        yield return [new[] { 10, 20, 30 }, new[] { new[] { 20, 25 } }, new[] { 10, 25, 30 }];

        yield return [new[] { 7, 8 }, new[] { new[] { 7, 9 }, new[] { 9, 7 } }, new[] { 7, 8 }];

        yield return
        [
            new[] { 4, 3, 2, 1 }, new[] { new[] { 4, 5 }, new[] { 3, 4 }, new[] { 2, 3 }, new[] { 1, 2 }, new[] { 5, 1 } }, new[] { 1, 4, 3, 2 }
        ];

        yield return [new[] { 100, 200, 300, 400 }, new[] { new[] { 400, 500 }, new[] { 100, 600 } }, new[] { 600, 200, 300, 500 }];

        yield return [new[] { 1, 3, 5, 7 }, new[] { new[] { 1, 2 }, new[] { 3, 4 }, new[] { 5, 6 }, new[] { 7, 8 } }, new[] { 2, 4, 6, 8 }];

        yield return [new[] { 2 }, new[] { new[] { 2, 3 }, new[] { 3, 4 }, new[] { 4, 5 }, new[] { 5, 6 } }, new[] { 6 }];

        yield return [new[] { 9, 8, 7 }, new[] { new[] { 8, 1 }, new[] { 1, 2 }, new[] { 2, 3 } }, new[] { 9, 3, 7 }];

        yield return [new[] { 1, 2 }, new[] { new[] { 2, 3 }, new[] { 1, 2 } }, new[] { 2, 3 }];

        yield return [new[] { 11, 22, 33, 44, 55 }, new[] { new[] { 33, 66 }, new[] { 11, 77 }, new[] { 55, 88 } }, new[] { 77, 22, 66, 44, 88 }];

        yield return [new[] { 6, 5, 4 }, new[] { new[] { 6, 1 }, new[] { 5, 2 }, new[] { 4, 3 }, new[] { 1, 4 } }, new[] { 4, 2, 3 }];

        yield return [new[] { 1, 999999 }, new[] { new[] { 999999, 1000000 }, new[] { 1, 999999 } }, new[] { 999999, 1000000 }];

        yield return [new[] { 3, 1, 2 }, new[] { new[] { 1, 4 }, new[] { 2, 1 }, new[] { 4, 2 } }, new[] { 3, 2, 1 }];

        yield return [new[] { 50, 40, 30, 20, 10 }, new[] { new[] { 10, 60 }, new[] { 50, 10 } }, new[] { 10, 40, 30, 20, 60 }];
    }
}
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

using LeetCode.Algorithms.ValidPrefixSumRearrangement;

namespace LeetCode.Tests.Algorithms.ValidPrefixSumRearrangement;

public abstract class ValidPrefixSumRearrangementTestsBase<T> where T : IValidPrefixSumRearrangement, new()
{
    [TestMethod]
    [DynamicData(nameof(GetTestData))]
    public void RearrangeArray_WithNumsAndK_ReturnsValidRearrangement(int[] nums, long k, int[] expectedSortedResult)
    {
        // Arrange
        var solution = new T();

        // Act
        var actualResult = solution.RearrangeArray(nums, k);

        // Assert
        int[] actualSortedResult = [.. actualResult];

        Array.Sort(actualSortedResult);

        Assert.AreSequenceEqual(expectedSortedResult, actualSortedResult);

        long prefixSum = 0;

        for (var i = 0; i < actualResult.Length; i++)
        {
            var num = actualResult[i];

            prefixSum += num;

            Assert.AreNotEqual(k, prefixSum);
        }
    }

    private static IEnumerable<object[]> GetTestData()
    {
        yield return [new[] { 3, 1, 4, 2 }, 5L, new[] { 1, 2, 3, 4 }];

        yield return [new[] { 1, 2, 3 }, 6L, Array.Empty<int>()];

        yield return [new[] { 5 }, 5L, Array.Empty<int>()];

        yield return [new[] { 5 }, 3L, new[] { 5 }];

        yield return [new[] { 5 }, 7L, new[] { 5 }];

        yield return [new[] { 2, 2, 2 }, 4L, Array.Empty<int>()];

        yield return [new[] { 2, 2, 2 }, 3L, new[] { 2, 2, 2 }];

        yield return [new[] { 2, 2, 2 }, 6L, Array.Empty<int>()];

        yield return [new[] { 1, 2, 3 }, 3L, new[] { 1, 2, 3 }];

        yield return [new[] { 3, 2, 2 }, 5L, new[] { 2, 2, 3 }];

        yield return [new[] { 1, 2, 2, 2 }, 3L, new[] { 1, 2, 2, 2 }];

        yield return [new[] { 1, 2, 2, 2 }, 5L, new[] { 1, 2, 2, 2 }];

        yield return [new[] { 1, 1, 1, 5 }, 2L, new[] { 1, 1, 1, 5 }];

        yield return [new[] { 5, 1, 1, 1 }, 3L, new[] { 1, 1, 1, 5 }];

        yield return [new[] { 1, 1, 2 }, 2L, new[] { 1, 1, 2 }];

        yield return [new[] { 10, 20 }, 10L, new[] { 10, 20 }];

        yield return [new[] { 2, 1 }, 1L, new[] { 1, 2 }];

        yield return [new[] { 20, 10, 10 }, 20L, new[] { 10, 10, 20 }];

        yield return [new[] { 3, 3, 3, 1 }, 7L, new[] { 1, 3, 3, 3 }];

        yield return [new[] { 7, 7, 7, 7, 7 }, 14L, Array.Empty<int>()];

        yield return [new[] { 4, 3, 2, 1 }, 100L, new[] { 1, 2, 3, 4 }];

        yield return [new[] { 4, 3, 2, 1 }, 10L, Array.Empty<int>()];

        yield return [new[] { 1, 1000000000 }, 1L, new[] { 1, 1000000000 }];

        yield return [new[] { 1000000000, 1000000000 }, 1000000000L, Array.Empty<int>()];

        yield return [new[] { 1000000000, 1000000000, 1000000000 }, 2000000000L, Array.Empty<int>()];

        yield return [new[] { 1000000000, 1000000000, 1000000000 }, 3000000000L, Array.Empty<int>()];

        yield return [new[] { 1000000000, 999999999, 1000000000 }, 2000000000L, new[] { 999999999, 1000000000, 1000000000 }];

        yield return [new[] { 1, 2, 3, 4, 5 }, 100000000000000L, new[] { 1, 2, 3, 4, 5 }];

        yield return [new[] { 2, 1, 3, 5 }, 3L, new[] { 1, 2, 3, 5 }];

        yield return [new[] { 4, 1, 4, 2 }, 7L, new[] { 1, 2, 4, 4 }];
    }
}
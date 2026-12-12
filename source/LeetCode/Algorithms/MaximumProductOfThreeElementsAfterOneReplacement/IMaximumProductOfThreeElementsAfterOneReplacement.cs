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

namespace LeetCode.Algorithms.MaximumProductOfThreeElementsAfterOneReplacement;

/// <summary>
///     https://leetcode.com/problems/maximum-product-of-three-elements-after-one-replacement/description/
/// </summary>
public interface IMaximumProductOfThreeElementsAfterOneReplacement
{
    /// <summary>
    ///     Finds the maximum product of three elements at distinct indices after replacing exactly one element with any
    ///     integer in the range [-100000, 100000].
    /// </summary>
    /// <param name="nums">The array of integers.</param>
    /// <returns>The maximum product achievable after a single replacement.</returns>
    long MaxProduct(int[] nums);
}
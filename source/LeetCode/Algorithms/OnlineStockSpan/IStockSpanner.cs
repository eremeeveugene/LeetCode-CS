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

namespace LeetCode.Algorithms.OnlineStockSpan;

/// <summary>
///     https://leetcode.com/problems/online-stock-span/description/
/// </summary>
public interface IStockSpanner
{
    /// <summary>
    ///     Records today's <paramref name="price" /> and returns its span.
    /// </summary>
    /// <param name="price">Today's stock price.</param>
    /// <returns>
    ///     The maximum number of consecutive days, ending with today and going backward, on which the price was less than or
    ///     equal to <paramref name="price" />.
    /// </returns>
    int Next(int price);
}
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

namespace LeetCode.Algorithms.StockPriceFluctuation;

/// <summary>
///     https://leetcode.com/problems/stock-price-fluctuation/description/
/// </summary>
public interface IStockPriceFluctuation
{
    /// <summary>
    ///     Records the price of the stock at the given timestamp, correcting any price previously recorded for it.
    /// </summary>
    /// <param name="timestamp">The timestamp of the price record.</param>
    /// <param name="price">The price of the stock at <paramref name="timestamp" />.</param>
    void Update(int timestamp, int price);

    /// <summary>
    ///     Returns the latest price of the stock.
    /// </summary>
    /// <returns>The price recorded at the latest timestamp.</returns>
    int Current();

    /// <summary>
    ///     Returns the maximum price of the stock across all current records.
    /// </summary>
    /// <returns>The maximum recorded price.</returns>
    int Maximum();

    /// <summary>
    ///     Returns the minimum price of the stock across all current records.
    /// </summary>
    /// <returns>The minimum recorded price.</returns>
    int Minimum();
}
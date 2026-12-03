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

/// <inheritdoc />
public sealed class StockPriceFluctuationSortedSet : IStockPriceFluctuation
{
    private readonly SortedSet<(int Price, int Timestamp)> _priceRecords = [];
    private readonly Dictionary<int, int> _timestampToPriceDictionary = [];
    private int _latestTimestamp;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(n)
    /// </remarks>
    public void Update(int timestamp, int price)
    {
        if (_timestampToPriceDictionary.TryGetValue(timestamp, out var previousPrice))
        {
            _priceRecords.Remove((previousPrice, timestamp));
        }

        _timestampToPriceDictionary[timestamp] = price;

        _priceRecords.Add((price, timestamp));

        _latestTimestamp = Math.Max(_latestTimestamp, timestamp);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Current()
    {
        return _timestampToPriceDictionary[_latestTimestamp];
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Maximum()
    {
        return _priceRecords.Max.Price;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Minimum()
    {
        return _priceRecords.Min.Price;
    }
}
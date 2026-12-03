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
/// <remarks>
///     Tracks current prices by timestamp and lazily removes outdated records from the minimum and maximum priority queues.
///     Space complexity - O(u), where u is the number of updates
/// </remarks>
public sealed class StockPriceFluctuationPriorityQueue : IStockPriceFluctuation
{
    private readonly PriorityQueue<(int Timestamp, int Price), int> _maxPriceQueue = new();
    private readonly PriorityQueue<(int Timestamp, int Price), int> _minPriceQueue = new();
    private readonly Dictionary<int, int> _timestampToPriceDictionary = [];
    private int _latestTimestamp;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log u)
    ///     Space complexity - O(1) amortized
    /// </remarks>
    public void Update(int timestamp, int price)
    {
        if (_timestampToPriceDictionary.TryGetValue(timestamp, out var previousPrice) && previousPrice == price)
        {
            return;
        }

        _timestampToPriceDictionary[timestamp] = price;

        _maxPriceQueue.Enqueue((timestamp, price), -price);
        _minPriceQueue.Enqueue((timestamp, price), price);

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
    ///     Time complexity - O(log u) amortized
    ///     Space complexity - O(1)
    /// </remarks>
    public int Maximum()
    {
        return GetTopPrice(_maxPriceQueue);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log u) amortized
    ///     Space complexity - O(1)
    /// </remarks>
    public int Minimum()
    {
        return GetTopPrice(_minPriceQueue);
    }

    /// <summary>
    ///     Discards outdated records from the front of the priority queue and returns the price of the first current record.
    /// </summary>
    /// <param name="priceQueue">The priority queue of price records.</param>
    /// <returns>The price of the first record that matches the current price of its timestamp.</returns>
    /// <remarks>
    ///     Time complexity - O(log u) amortized
    ///     Space complexity - O(1)
    /// </remarks>
    private int GetTopPrice(PriorityQueue<(int Timestamp, int Price), int> priceQueue)
    {
        var priceRecord = priceQueue.Peek();

        while (_timestampToPriceDictionary[priceRecord.Timestamp] != priceRecord.Price)
        {
            priceQueue.Dequeue();

            priceRecord = priceQueue.Peek();
        }

        return priceRecord.Price;
    }
}
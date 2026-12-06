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

/// <inheritdoc />
/// <remarks>
///     Keeps a monotonically decreasing stack of prices with the span each one has already absorbed.
/// </remarks>
public sealed class StockSpannerStack : IStockSpanner
{
    private readonly Stack<(int Price, int Span)> _stack = new();

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1) amortized
    ///     Space complexity - O(n)
    /// </remarks>
    public int Next(int price)
    {
        var span = 1;

        while (_stack.TryPeek(out var top) && top.Price <= price)
        {
            span += top.Span;

            _stack.Pop();
        }

        _stack.Push((price, span));

        return span;
    }
}
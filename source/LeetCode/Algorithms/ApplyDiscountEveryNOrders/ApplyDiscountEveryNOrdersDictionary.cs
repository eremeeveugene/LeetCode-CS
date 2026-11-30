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

namespace LeetCode.Algorithms.ApplyDiscountEveryNOrders;

/// <inheritdoc />
public sealed class ApplyDiscountEveryNOrdersDictionary : IApplyDiscountEveryNOrders
{
    private readonly double _discountMultiplier;
    private readonly int _n;
    private readonly Dictionary<int, int> _productToPriceDictionary;

    private int _customersCount;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ApplyDiscountEveryNOrdersDictionary" /> class.
    /// </summary>
    /// <param name="n">Every n-th customer receives the discount.</param>
    /// <param name="discount">The discount percentage.</param>
    /// <param name="products">The product identifiers.</param>
    /// <param name="prices">The prices, where prices[i] is the price of products[i].</param>
    /// <remarks>
    ///     Time complexity - O(p)
    ///     Space complexity - O(p)
    /// </remarks>
    public ApplyDiscountEveryNOrdersDictionary(int n, int discount, int[] products, int[] prices)
    {
        _n = n;
        _discountMultiplier = (100 - discount) / 100.0;

        var productsLength = products.Length;

        _productToPriceDictionary = new Dictionary<int, int>(productsLength);

        for (var i = 0; i < productsLength; i++)
        {
            var productId = products[i];
            var price = prices[i];

            _productToPriceDictionary.Add(productId, price);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(k)
    ///     Space complexity - O(1)
    /// </remarks>
    public double GetBill(int[] product, int[] amount)
    {
        _customersCount++;

        var productLength = product.Length;
        var subtotal = 0;

        for (var i = 0; i < productLength; i++)
        {
            var productId = product[i];
            var productAmount = amount[i];

            var price = _productToPriceDictionary[productId];

            subtotal += price * productAmount;
        }

        if (_customersCount == _n)
        {
            _customersCount = 0;

            return subtotal * _discountMultiplier;
        }

        return subtotal;
    }
}
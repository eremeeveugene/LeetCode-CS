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

/// <summary>
///     https://leetcode.com/problems/apply-discount-every-n-orders/description/
/// </summary>
public interface IApplyDiscountEveryNOrders
{
    /// <summary>
    ///     Computes the bill of the next customer, applying the discount if the customer is every n-th one.
    /// </summary>
    /// <param name="product">The identifiers of the products the customer purchased.</param>
    /// <param name="amount">The amount of each product the customer purchased, where amount[j] matches product[j].</param>
    /// <returns>The final total of the bill with the discount applied, if any.</returns>
    double GetBill(int[] product, int[] amount);
}
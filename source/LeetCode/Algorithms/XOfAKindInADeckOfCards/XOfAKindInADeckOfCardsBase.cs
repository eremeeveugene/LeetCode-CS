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

namespace LeetCode.Algorithms.XOfAKindInADeckOfCards;

/// <inheritdoc />
/// <remarks>
///     A group size X works only if it divides the count of every card value, so the deck can be partitioned exactly
///     when the greatest common divisor of all the counts is at least two.
/// </remarks>
public abstract class XOfAKindInADeckOfCardsBase : IXOfAKindInADeckOfCards
{
    /// <inheritdoc />
    public abstract bool HasGroupsSizeX(int[] deck);

    /// <summary>
    ///     Computes the greatest common divisor of <paramref name="a" /> and <paramref name="b" /> with the Euclidean
    ///     algorithm.
    /// </summary>
    /// <param name="a">The first non-negative number.</param>
    /// <param name="b">The second non-negative number.</param>
    /// <returns>The greatest common divisor of <paramref name="a" /> and <paramref name="b" />.</returns>
    /// <remarks>
    ///     Time complexity - O(log min(a, b))
    ///     Space complexity - O(1)
    /// </remarks>
    protected static int GetGcd(int a, int b)
    {
        while (b > 0)
        {
            (a, b) = (b, a % b);
        }

        return a;
    }
}
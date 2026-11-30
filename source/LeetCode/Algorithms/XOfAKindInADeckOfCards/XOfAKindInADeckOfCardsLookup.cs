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
public sealed class XOfAKindInADeckOfCardsLookup : XOfAKindInADeckOfCardsBase
{
    private const int CardValuesCount = 10_000;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m * log n)
    ///     Space complexity - O(m)
    /// </remarks>
    public override bool HasGroupsSizeX(int[] deck)
    {
        var n = deck.Length;

        Span<int> cardCounts = stackalloc int[CardValuesCount];

        for (var i = 0; i < n; i++)
        {
            var card = deck[i];

            cardCounts[card]++;
        }

        var gcd = 0;

        for (var i = 0; i < CardValuesCount; i++)
        {
            var cardCount = cardCounts[i];

            gcd = GetGcd(gcd, cardCount);
        }

        return gcd >= 2;
    }
}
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

/// <summary>
///     https://leetcode.com/problems/x-of-a-kind-in-a-deck-of-cards/description/
/// </summary>
public interface IXOfAKindInADeckOfCards
{
    /// <summary>
    ///     Determines whether <paramref name="deck" /> can be partitioned into one or more groups of the same size
    ///     greater than one, where every group contains cards with the same value.
    /// </summary>
    /// <param name="deck">The values written on the cards of the deck.</param>
    /// <returns><see langword="true" /> if such a partition exists; otherwise, <see langword="false" />.</returns>
    bool HasGroupsSizeX(int[] deck);
}
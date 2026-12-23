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

namespace LeetCode.Algorithms.TotalCharacterScore;

/// <summary>
///     https://leetcode.com/problems/total-character-score/description/
/// </summary>
public interface ITotalCharacterScore
{
    /// <summary>
    ///     Calculates the total score of <paramref name="word" />, where the first <c>limits[i]</c> occurrences of
    ///     <c>chars[i]</c> earn 1 point each and all other characters earn 0 points.
    /// </summary>
    /// <param name="word">The string of lowercase letters to score.</param>
    /// <param name="chars">The unique lowercase letters that can earn points.</param>
    /// <param name="limits">The maximum number of scoring occurrences for each character in <paramref name="chars" />.</param>
    /// <returns>The sum of the points earned by all characters of <paramref name="word" />.</returns>
    int CalculateScore(string word, string chars, int[] limits);
}
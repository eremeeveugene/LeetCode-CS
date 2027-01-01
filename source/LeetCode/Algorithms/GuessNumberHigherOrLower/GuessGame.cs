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

namespace LeetCode.Algorithms.GuessNumberHigherOrLower;

/// <summary>
///     Represents the guess API, which compares a guess with the picked number.
/// </summary>
public abstract class GuessGame
{
    private readonly int _pickedNumber;

    protected GuessGame(int pickedNumber)
    {
        _pickedNumber = pickedNumber;
    }

    /// <summary>
    ///     Compares <paramref name="num" /> with the picked number.
    /// </summary>
    /// <param name="num">The number to guess.</param>
    /// <returns>
    ///     0 if the guess is correct, 1 if the picked number is higher than the guess, or -1 if the picked number is lower.
    /// </returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    protected int Guess(int num)
    {
        if (num == _pickedNumber)
        {
            return 0;
        }

        if (num < _pickedNumber)
        {
            return 1;
        }

        return -1;
    }
}
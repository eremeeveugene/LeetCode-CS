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

namespace LeetCode.Algorithms.DecryptTheMessage;

/// <summary>
///     https://leetcode.com/problems/decrypt-the-message/description/
/// </summary>
public interface IDecryptTheMessage
{
    /// <summary>
    ///     Decrypts every space-separated token of <paramref name="s" /> by shifting its letters backward (wrapping
    ///     from 'a' to 'z') by the key that follows the '#' and dropping the key.
    /// </summary>
    /// <param name="s">The encrypted message of tokens like "abc#1" separated by single spaces.</param>
    /// <returns>The decrypted words in their original order, separated by single spaces.</returns>
    string DecryptMessage(string s);
}
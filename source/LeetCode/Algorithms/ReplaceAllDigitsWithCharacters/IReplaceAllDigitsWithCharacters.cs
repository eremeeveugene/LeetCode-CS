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

namespace LeetCode.Algorithms.ReplaceAllDigitsWithCharacters;

/// <summary>
///     https://leetcode.com/problems/replace-all-digits-with-characters/description/
/// </summary>
public interface IReplaceAllDigitsWithCharacters
{
    /// <summary>
    ///     Replaces every digit at an odd index with the character that many positions after the preceding letter.
    /// </summary>
    /// <param name="s">The string with lowercase English letters at even indices and digits at odd indices.</param>
    /// <returns>The string after replacing all digits.</returns>
    string ReplaceDigits(string s);
}
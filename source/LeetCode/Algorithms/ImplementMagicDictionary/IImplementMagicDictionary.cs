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

namespace LeetCode.Algorithms.ImplementMagicDictionary;

/// <summary>
///     https://leetcode.com/problems/implement-magic-dictionary/description/
/// </summary>
public interface IImplementMagicDictionary
{
    /// <summary>
    ///     Sets the data structure with an array of distinct strings <paramref name="dictionary" />.
    /// </summary>
    /// <param name="dictionary">The distinct words to store.</param>
    void BuildDict(string[] dictionary);

    /// <summary>
    ///     Determines whether exactly one character of <paramref name="searchWord" /> can be changed to match any word in
    ///     the data structure.
    /// </summary>
    /// <param name="searchWord">The word to search for.</param>
    /// <returns>
    ///     <see langword="true" /> if changing exactly one character of <paramref name="searchWord" /> matches a stored
    ///     word; otherwise, <see langword="false" />.
    /// </returns>
    bool Search(string searchWord);
}
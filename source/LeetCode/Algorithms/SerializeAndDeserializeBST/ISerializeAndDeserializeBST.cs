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

using LeetCode.Core.Models;

namespace LeetCode.Algorithms.SerializeAndDeserializeBST;

/// <summary>
///     https://leetcode.com/problems/serialize-and-deserialize-bst/description/
/// </summary>
public interface ISerializeAndDeserializeBST
{
    /// <summary>
    ///     Encodes a binary search tree to a single string.
    /// </summary>
    /// <param name="root">The root of the binary search tree, or <c>null</c> for an empty tree.</param>
    /// <returns>The string representation of the tree.</returns>
    string Serialize(TreeNode? root);

    /// <summary>
    ///     Decodes a string produced by <see cref="Serialize" /> back to the binary search tree.
    /// </summary>
    /// <param name="data">The string representation of the tree.</param>
    /// <returns>The root of the decoded binary search tree, or <c>null</c> for an empty tree.</returns>
    TreeNode? Deserialize(string data);
}
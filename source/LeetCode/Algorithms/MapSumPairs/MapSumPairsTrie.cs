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

namespace LeetCode.Algorithms.MapSumPairs;

/// <inheritdoc />
/// <remarks>
///     Stores the keys in a trie whose nodes keep the sum of the values of all keys passing through them, and whose
///     end nodes keep the value of their key.
/// </remarks>
public sealed class MapSumPairsTrie : IMapSumPairs
{
    private const int AlphabetSize = 'z' - 'a' + 1;

    private readonly Node _root = new();

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(m), where m is the length of key
    ///     Space complexity - O(m), where m is the length of key
    /// </remarks>
    public void Insert(string key, int val)
    {
        var endNode = GetOrCreateEndNode(key);
        var delta = val - endNode.Value;

        endNode.Value = val;

        var currentNode = _root;

        var n = key.Length;

        for (var i = 0; i < n; i++)
        {
            var letter = key[i];
            var letterIndex = GetLetterIndex(letter);

            currentNode = currentNode.Nodes[letterIndex]!;
            currentNode.Sum += delta;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(m), where m is the length of prefix
    ///     Space complexity - O(1)
    /// </remarks>
    public int Sum(string prefix)
    {
        var currentNode = _root;

        var n = prefix.Length;

        for (var i = 0; i < n; i++)
        {
            var letter = prefix[i];
            var letterIndex = GetLetterIndex(letter);

            currentNode = currentNode.Nodes[letterIndex];

            if (currentNode == null)
            {
                return 0;
            }
        }

        return currentNode.Sum;
    }

    /// <summary>
    ///     Returns the trie node that ends <paramref name="key" />, creating the missing nodes along its path.
    /// </summary>
    /// <param name="key">The key whose end node to return.</param>
    /// <returns>The trie node that ends <paramref name="key" />.</returns>
    /// <remarks>
    ///     Time complexity - O(m), where m is the length of key
    ///     Space complexity - O(m), where m is the length of key
    /// </remarks>
    private Node GetOrCreateEndNode(string key)
    {
        var currentNode = _root;

        var n = key.Length;

        for (var i = 0; i < n; i++)
        {
            var letter = key[i];
            var letterIndex = GetLetterIndex(letter);

            currentNode = currentNode.Nodes[letterIndex] ??= new Node();
        }

        return currentNode;
    }

    /// <summary>
    ///     Converts a lowercase English letter to its zero-based index in the alphabet.
    /// </summary>
    /// <param name="letter">The lowercase English letter.</param>
    /// <returns>The zero-based index of the letter in the alphabet.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetLetterIndex(char letter)
    {
        return letter - 'a';
    }

    private sealed class Node
    {
        public Node?[] Nodes { get; } = new Node[AlphabetSize];

        public int Sum { get; set; }

        public int Value { get; set; }
    }
}
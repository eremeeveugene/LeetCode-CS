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

/// <inheritdoc />
/// <remarks>
///     Stores the words in a trie and searches it allowing exactly one mismatched character.
/// </remarks>
public sealed class ImplementMagicDictionaryTrie : IImplementMagicDictionary
{
    private const int AlphabetSize = 'z' - 'a' + 1;

    private readonly Node _root = new();

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n * m), where n is the number of words and m is the maximum word length
    ///     Space complexity - O(n * m), where n is the number of words and m is the maximum word length
    /// </remarks>
    public void BuildDict(string[] dictionary)
    {
        var n = dictionary.Length;

        for (var i = 0; i < n; i++)
        {
            var word = dictionary[i];

            Insert(word);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(26 * m^2), where m is the length of searchWord
    ///     Space complexity - O(m), where m is the length of searchWord
    /// </remarks>
    public bool Search(string searchWord)
    {
        return SearchWithOneChange(_root, searchWord, 0);
    }

    /// <summary>
    ///     Inserts <paramref name="word" /> into the trie.
    /// </summary>
    /// <param name="word">The word to insert.</param>
    /// <remarks>
    ///     Time complexity - O(m), where m is the length of word
    ///     Space complexity - O(m), where m is the length of word
    /// </remarks>
    private void Insert(string word)
    {
        var currentNode = _root;

        for (var i = 0; i < word.Length; i++)
        {
            var letterIndex = word[i] - 'a';

            currentNode = currentNode.Nodes[letterIndex] ??= new Node();
        }

        currentNode.IsWord = true;
    }

    /// <summary>
    ///     Determines whether the suffix of <paramref name="searchWord" /> starting at <paramref name="index" />, with
    ///     exactly one character changed, is a word stored below <paramref name="node" />.
    /// </summary>
    /// <param name="node">The trie node matching the prefix of <paramref name="searchWord" /> before <paramref name="index" />.</param>
    /// <param name="searchWord">The word to search for.</param>
    /// <param name="index">The index of the first character of the suffix to match.</param>
    /// <returns>
    ///     <see langword="true" /> if the suffix matches a stored word after exactly one change; otherwise,
    ///     <see langword="false" />.
    /// </returns>
    /// <remarks>
    ///     Time complexity - O(26 * m^2), where m is the length of searchWord
    ///     Space complexity - O(m), where m is the length of searchWord
    /// </remarks>
    private static bool SearchWithOneChange(Node node, string searchWord, int index)
    {
        if (index == searchWord.Length)
        {
            return false;
        }

        var letterIndex = searchWord[index] - 'a';
        var nextIndex = index + 1;

        for (var i = 0; i < AlphabetSize; i++)
        {
            var childNode = node.Nodes[i];

            if (childNode == null)
            {
                continue;
            }

            if (i == letterIndex)
            {
                var isFoundWithOneChange = SearchWithOneChange(childNode, searchWord, nextIndex);

                if (isFoundWithOneChange)
                {
                    return true;
                }

                continue;
            }

            var isFoundExactly = SearchExactly(childNode, searchWord, nextIndex);

            if (isFoundExactly)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Determines whether the suffix of <paramref name="searchWord" /> starting at <paramref name="index" />, unchanged,
    ///     is a word stored below <paramref name="node" />.
    /// </summary>
    /// <param name="node">The trie node matching the prefix of <paramref name="searchWord" /> before <paramref name="index" />.</param>
    /// <param name="searchWord">The word to search for.</param>
    /// <param name="index">The index of the first character of the suffix to match.</param>
    /// <returns>
    ///     <see langword="true" /> if the suffix matches a stored word exactly; otherwise, <see langword="false" />.
    /// </returns>
    /// <remarks>
    ///     Time complexity - O(m), where m is the length of searchWord
    ///     Space complexity - O(1)
    /// </remarks>
    private static bool SearchExactly(Node node, string searchWord, int index)
    {
        var currentNode = node;

        for (var i = index; i < searchWord.Length; i++)
        {
            var letterIndex = searchWord[i] - 'a';

            currentNode = currentNode.Nodes[letterIndex];

            if (currentNode == null)
            {
                return false;
            }
        }

        return currentNode.IsWord;
    }

    private sealed class Node
    {
        public Node?[] Nodes { get; } = new Node[AlphabetSize];

        public bool IsWord { get; set; }
    }
}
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

using System.Numerics;

namespace LeetCode.Algorithms.RangeFrequencyQueries;

/// <inheritdoc />
/// <remarks>
///     Splits the array into blocks of 64 positions; for each value keeps a bitmask of the blocks it occupies and, per
///     occupied block, a bitmask of its positions and the count of earlier occurrences, so a prefix frequency takes a
///     few population counts.
/// </remarks>
public sealed class RangeFrequencyQueriesBitmask : IRangeFrequencyQueries
{
    private const int MaxValue = 10_000;
    private const int ValuesCount = MaxValue + 1;
    private const int BlockShift = 6;
    private const int BitIndexMask = 63;

    private readonly ulong[] _occupiedBlockBits;
    private readonly ulong[] _occupiedBlockMasks;
    private readonly int[] _occupiedBlockPrefixCounts;
    private readonly int[] _occupiedBlockRanks;
    private readonly int[] _occupiedBlockStarts;
    private readonly int _wordsPerValue;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RangeFrequencyQueriesBitmask" /> class.
    /// </summary>
    /// <param name="arr">The array to answer frequency queries on.</param>
    /// <remarks>
    ///     Time complexity - O(n + V * w), where V is the number of possible values and w = n / 4096
    ///     Space complexity - O(n + V * w), where V is the number of possible values and w = n / 4096
    /// </remarks>
    public RangeFrequencyQueriesBitmask(int[] arr)
    {
        var n = arr.Length;
        var blocksCount = (n >> BlockShift) + 1;

        _wordsPerValue = (blocksCount >> BlockShift) + 1;
        _occupiedBlockBits = new ulong[ValuesCount * _wordsPerValue];
        _occupiedBlockRanks = new int[ValuesCount * _wordsPerValue];
        _occupiedBlockStarts = new int[ValuesCount + 1];

        var lastBlocks = new int[ValuesCount];

        Array.Fill(lastBlocks, -1);

        for (var i = 0; i < n; i++)
        {
            var value = arr[i];
            var block = i >> BlockShift;

            if (lastBlocks[value] == block)
            {
                continue;
            }

            lastBlocks[value] = block;

            var wordIndex = (value * _wordsPerValue) + (block >> BlockShift);

            _occupiedBlockBits[wordIndex] |= 1UL << (block & BitIndexMask);
            _occupiedBlockStarts[value + 1]++;
        }

        for (var value = 0; value < ValuesCount; value++)
        {
            _occupiedBlockStarts[value + 1] += _occupiedBlockStarts[value] + 1;
        }

        var entriesCount = _occupiedBlockStarts[ValuesCount];

        _occupiedBlockMasks = new ulong[entriesCount];
        _occupiedBlockPrefixCounts = new int[entriesCount];

        var entryIndices = new int[ValuesCount];
        var frequencies = new int[ValuesCount];

        for (var value = 0; value < ValuesCount; value++)
        {
            entryIndices[value] = _occupiedBlockStarts[value] - 1;
        }

        Array.Fill(lastBlocks, -1);

        for (var i = 0; i < n; i++)
        {
            var value = arr[i];
            var block = i >> BlockShift;

            if (lastBlocks[value] < block)
            {
                lastBlocks[value] = block;
                entryIndices[value]++;

                _occupiedBlockPrefixCounts[entryIndices[value]] = frequencies[value];
            }

            var entryIndex = entryIndices[value];

            _occupiedBlockMasks[entryIndex] |= 1UL << (i & BitIndexMask);
            frequencies[value]++;
        }

        for (var value = 0; value < ValuesCount; value++)
        {
            var sentinelIndex = _occupiedBlockStarts[value + 1] - 1;

            _occupiedBlockPrefixCounts[sentinelIndex] = frequencies[value];

            var baseIndex = value * _wordsPerValue;
            var rank = 0;

            for (var word = 0; word < _wordsPerValue; word++)
            {
                var wordIndex = baseIndex + word;

                _occupiedBlockRanks[wordIndex] = rank;

                var occupiedBlocksCount = BitOperations.PopCount(_occupiedBlockBits[wordIndex]);

                rank += occupiedBlocksCount;
            }
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Query(int left, int right, int value)
    {
        var endFrequency = GetPrefixFrequency(value, right + 1);
        var startFrequency = GetPrefixFrequency(value, left);

        return endFrequency - startFrequency;
    }

    /// <summary>
    ///     Counts the occurrences of <paramref name="value" /> among the first <paramref name="length" /> elements.
    /// </summary>
    /// <param name="value">The value whose occurrences are counted.</param>
    /// <param name="length">The number of leading elements to look at.</param>
    /// <returns>The number of times <paramref name="value" /> occurs before index <paramref name="length" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private int GetPrefixFrequency(int value, int length)
    {
        var block = length >> BlockShift;
        var blockBit = block & BitIndexMask;
        var wordIndex = (value * _wordsPerValue) + (block >> BlockShift);
        var word = _occupiedBlockBits[wordIndex];
        var earlierBlocksMask = (1UL << blockBit) - 1;
        var earlierBlocksCount = BitOperations.PopCount(word & earlierBlocksMask);
        var entryIndex = _occupiedBlockStarts[value] + _occupiedBlockRanks[wordIndex] + earlierBlocksCount;
        var frequency = _occupiedBlockPrefixCounts[entryIndex];

        if (((word >> blockBit) & 1) == 0)
        {
            return frequency;
        }

        var earlierPositionsMask = (1UL << (length & BitIndexMask)) - 1;
        var earlierPositionsCount = BitOperations.PopCount(_occupiedBlockMasks[entryIndex] & earlierPositionsMask);

        return frequency + earlierPositionsCount;
    }
}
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
        var blocksCount = GetBlock(n) + 1;

        _wordsPerValue = GetWord(blocksCount) + 1;
        _occupiedBlockBits = new ulong[ValuesCount * _wordsPerValue];
        _occupiedBlockRanks = new int[ValuesCount * _wordsPerValue];
        _occupiedBlockStarts = new int[ValuesCount + 1];

        MarkOccupiedBlocks(arr);
        BuildOccupiedBlockStarts();

        var entriesCount = _occupiedBlockStarts[ValuesCount];

        _occupiedBlockMasks = new ulong[entriesCount];
        _occupiedBlockPrefixCounts = new int[entriesCount];

        var frequencies = FillOccupiedBlockEntries(arr);

        FillTotalFrequencies(frequencies);
        BuildOccupiedBlockRanks();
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
        var block = GetBlock(length);
        var blockBitIndex = GetBitIndex(block);
        var wordIndex = GetWordIndex(value, block);
        var occupiedBlocks = _occupiedBlockBits[wordIndex];
        var earlierBlocksCount = CountLowerBits(occupiedBlocks, blockBitIndex);
        var entryIndex = _occupiedBlockStarts[value] + _occupiedBlockRanks[wordIndex] + earlierBlocksCount;
        var frequency = _occupiedBlockPrefixCounts[entryIndex];
        var isBlockOccupied = IsBitSet(occupiedBlocks, blockBitIndex);

        if (!isBlockOccupied)
        {
            return frequency;
        }

        var positionBitIndex = GetBitIndex(length);
        var earlierPositionsCount = CountLowerBits(_occupiedBlockMasks[entryIndex], positionBitIndex);

        return frequency + earlierPositionsCount;
    }

    /// <summary>
    ///     Marks every block each value occupies and counts the occupied blocks per value one slot ahead in the starts.
    /// </summary>
    /// <param name="arr">The array to index.</param>
    /// <remarks>
    ///     Time complexity - O(n + V), where V is the number of possible values
    ///     Space complexity - O(V), where V is the number of possible values
    /// </remarks>
    private void MarkOccupiedBlocks(int[] arr)
    {
        var n = arr.Length;
        var lastBlocks = new int[ValuesCount];

        Array.Fill(lastBlocks, -1);

        for (var i = 0; i < n; i++)
        {
            var value = arr[i];
            var block = GetBlock(i);

            if (lastBlocks[value] == block)
            {
                continue;
            }

            lastBlocks[value] = block;

            var wordIndex = GetWordIndex(value, block);
            var blockBitIndex = GetBitIndex(block);

            SetBit(ref _occupiedBlockBits[wordIndex], blockBitIndex);

            _occupiedBlockStarts[value + 1]++;
        }
    }

    /// <summary>
    ///     Turns the per-value occupied block counts into start offsets, reserving one sentinel entry per value.
    /// </summary>
    /// <remarks>
    ///     Time complexity - O(V), where V is the number of possible values
    ///     Space complexity - O(1)
    /// </remarks>
    private void BuildOccupiedBlockStarts()
    {
        for (var value = 0; value < ValuesCount; value++)
        {
            _occupiedBlockStarts[value + 1] += _occupiedBlockStarts[value] + 1;
        }
    }

    /// <summary>
    ///     Records, for every occupied block, the positions of its value and the count of that value's earlier occurrences.
    /// </summary>
    /// <param name="arr">The array to index.</param>
    /// <returns>The total frequency of every value.</returns>
    /// <remarks>
    ///     Time complexity - O(n + V), where V is the number of possible values
    ///     Space complexity - O(V), where V is the number of possible values
    /// </remarks>
    private int[] FillOccupiedBlockEntries(int[] arr)
    {
        var n = arr.Length;
        var lastBlocks = new int[ValuesCount];
        var entryIndices = new int[ValuesCount];
        var frequencies = new int[ValuesCount];

        Array.Fill(lastBlocks, -1);

        for (var value = 0; value < ValuesCount; value++)
        {
            entryIndices[value] = _occupiedBlockStarts[value] - 1;
        }

        for (var i = 0; i < n; i++)
        {
            var value = arr[i];
            var block = GetBlock(i);

            if (lastBlocks[value] < block)
            {
                lastBlocks[value] = block;
                entryIndices[value]++;

                _occupiedBlockPrefixCounts[entryIndices[value]] = frequencies[value];
            }

            var entryIndex = entryIndices[value];
            var positionBitIndex = GetBitIndex(i);

            SetBit(ref _occupiedBlockMasks[entryIndex], positionBitIndex);

            frequencies[value]++;
        }

        return frequencies;
    }

    /// <summary>
    ///     Stores each value's total frequency in its sentinel entry, which answers prefixes past its last occupied block.
    /// </summary>
    /// <param name="frequencies">The total frequency of every value.</param>
    /// <remarks>
    ///     Time complexity - O(V), where V is the number of possible values
    ///     Space complexity - O(1)
    /// </remarks>
    private void FillTotalFrequencies(int[] frequencies)
    {
        for (var value = 0; value < ValuesCount; value++)
        {
            var sentinelIndex = _occupiedBlockStarts[value + 1] - 1;

            _occupiedBlockPrefixCounts[sentinelIndex] = frequencies[value];
        }
    }

    /// <summary>
    ///     Stores, for every bitmap word, the number of occupied blocks in the earlier words of the same value.
    /// </summary>
    /// <remarks>
    ///     Time complexity - O(V * w), where V is the number of possible values and w = n / 4096
    ///     Space complexity - O(1)
    /// </remarks>
    private void BuildOccupiedBlockRanks()
    {
        for (var value = 0; value < ValuesCount; value++)
        {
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

    /// <summary>
    ///     Finds the index of the bitmap word that holds the occupancy bit of <paramref name="block" /> for
    ///     <paramref name="value" />.
    /// </summary>
    /// <param name="value">The value whose block bitmap is addressed.</param>
    /// <param name="block">The block whose occupancy bit is addressed.</param>
    /// <returns>The index into the block bitmaps of the word that holds the bit.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private int GetWordIndex(int value, int block)
    {
        var word = GetWord(block);

        return (value * _wordsPerValue) + word;
    }

    /// <summary>
    ///     Finds the block that contains <paramref name="position" />.
    /// </summary>
    /// <param name="position">The position in the array.</param>
    /// <returns>The index of the 64-position block that contains <paramref name="position" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetBlock(int position)
    {
        return position >> BlockShift;
    }

    /// <summary>
    ///     Finds the bitmap word, relative to the start of a value's bitmap, that holds the bit of <paramref name="block" />.
    /// </summary>
    /// <param name="block">The block whose word is looked up.</param>
    /// <returns>The index of the 64-block word that holds <paramref name="block" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetWord(int block)
    {
        return block >> BlockShift;
    }

    /// <summary>
    ///     Finds the bit that represents <paramref name="index" /> inside its 64-bit word.
    /// </summary>
    /// <param name="index">The position or block to locate.</param>
    /// <returns>The bit index, from 0 to 63, of <paramref name="index" /> inside its word.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetBitIndex(int index)
    {
        return index & BitIndexMask;
    }

    /// <summary>
    ///     Sets the bit at <paramref name="bitIndex" /> in <paramref name="bits" />.
    /// </summary>
    /// <param name="bits">The word to update.</param>
    /// <param name="bitIndex">The index of the bit to set.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static void SetBit(ref ulong bits, int bitIndex)
    {
        bits |= 1UL << bitIndex;
    }

    /// <summary>
    ///     Checks whether the bit at <paramref name="bitIndex" /> is set in <paramref name="bits" />.
    /// </summary>
    /// <param name="bits">The word to inspect.</param>
    /// <param name="bitIndex">The index of the bit to check.</param>
    /// <returns><see langword="true" /> if the bit is set; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static bool IsBitSet(ulong bits, int bitIndex)
    {
        var bit = (bits >> bitIndex) & 1;

        return bit == 1;
    }

    /// <summary>
    ///     Counts the set bits of <paramref name="bits" /> below <paramref name="bitIndex" />.
    /// </summary>
    /// <param name="bits">The word to inspect.</param>
    /// <param name="bitIndex">The exclusive upper bit index.</param>
    /// <returns>The number of set bits at indices less than <paramref name="bitIndex" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int CountLowerBits(ulong bits, int bitIndex)
    {
        var lowerBitsMask = (1UL << bitIndex) - 1;

        return BitOperations.PopCount(bits & lowerBitsMask);
    }
}
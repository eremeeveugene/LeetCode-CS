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

namespace LeetCode.Algorithms.FrequencyTracker;

/// <inheritdoc />
/// <remarks>
///     Tracks each number's frequency and how many numbers share each frequency.
/// </remarks>
public sealed class FrequencyTrackerDictionary : IFrequencyTracker
{
    private readonly Dictionary<int, int> _frequencyToCountDictionary = new();
    private readonly Dictionary<int, int> _numberToFrequencyDictionary = new();

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public void Add(int number)
    {
        var frequency = _numberToFrequencyDictionary.GetValueOrDefault(number);
        var nextFrequency = frequency + 1;

        DecrementFrequencyCount(frequency);

        _numberToFrequencyDictionary[number] = nextFrequency;

        IncrementFrequencyCount(nextFrequency);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public void DeleteOne(int number)
    {
        var frequency = _numberToFrequencyDictionary.GetValueOrDefault(number);

        if (frequency == 0)
        {
            return;
        }

        var nextFrequency = frequency - 1;

        DecrementFrequencyCount(frequency);

        if (nextFrequency == 0)
        {
            _numberToFrequencyDictionary.Remove(number);

            return;
        }

        _numberToFrequencyDictionary[number] = nextFrequency;

        IncrementFrequencyCount(nextFrequency);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public bool HasFrequency(int frequency)
    {
        return _frequencyToCountDictionary.ContainsKey(frequency);
    }

    /// <summary>
    ///     Increments the number of values that occur exactly <paramref name="frequency" /> times.
    /// </summary>
    /// <param name="frequency">The frequency whose count is incremented.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private void IncrementFrequencyCount(int frequency)
    {
        var count = _frequencyToCountDictionary.GetValueOrDefault(frequency);

        _frequencyToCountDictionary[frequency] = count + 1;
    }

    /// <summary>
    ///     Decrements the number of values that occur exactly <paramref name="frequency" /> times, removing the entry when it
    ///     reaches zero.
    /// </summary>
    /// <param name="frequency">The frequency whose count is decremented; zero is ignored.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private void DecrementFrequencyCount(int frequency)
    {
        if (frequency == 0)
        {
            return;
        }

        var count = _frequencyToCountDictionary[frequency];

        if (count == 1)
        {
            _frequencyToCountDictionary.Remove(frequency);

            return;
        }

        _frequencyToCountDictionary[frequency] = count - 1;
    }
}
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

namespace LeetCode.Algorithms.BulbSwitcher2;

/// <inheritdoc />
public sealed class BulbSwitcher2Math : IBulbSwitcher2
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int FlipLights(int n, int presses)
    {
        if (presses == 0)
        {
            return 1;
        }

        return n switch
        {
            1 => 2,
            2 => presses == 1 ? 3 : 4,
            _ => presses switch
            {
                1 => 4,
                2 => 7,
                _ => 8
            }
        };
    }
}
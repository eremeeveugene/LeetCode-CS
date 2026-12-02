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

namespace LeetCode.Algorithms.DesignSql;

/// <summary>
///     https://leetcode.com/problems/design-sql/description/
/// </summary>
public interface IDesignSql
{
    /// <summary>
    ///     Inserts a row into the table, assigning it the next auto-incremented id.
    /// </summary>
    /// <param name="name">The name of the table.</param>
    /// <param name="row">The cell values of the row.</param>
    /// <returns>
    ///     <see langword="true" /> if the row was inserted; <see langword="false" /> if the table does not exist or the row
    ///     length does not match the number of columns.
    /// </returns>
    bool Ins(string name, IList<string> row);

    /// <summary>
    ///     Removes the row with the specified id from the table, if both exist.
    /// </summary>
    /// <param name="name">The name of the table.</param>
    /// <param name="rowId">The 1-based id of the row to remove.</param>
    void Rmv(string name, int rowId);

    /// <summary>
    ///     Selects the value of a single cell from the table.
    /// </summary>
    /// <param name="name">The name of the table.</param>
    /// <param name="rowId">The 1-based id of the row.</param>
    /// <param name="columnId">The 1-based id of the column.</param>
    /// <returns>The value of the cell, or "&lt;null&gt;" if the table or the cell does not exist.</returns>
    string Sel(string name, int rowId, int columnId);

    /// <summary>
    ///     Exports all rows of the table in csv format, ordered by row id.
    /// </summary>
    /// <param name="name">The name of the table.</param>
    /// <returns>
    ///     The rows of the table, each formatted as the row id followed by its cell values, separated by ",", or an empty
    ///     array if the table does not exist.
    /// </returns>
    IList<string> Exp(string name);
}
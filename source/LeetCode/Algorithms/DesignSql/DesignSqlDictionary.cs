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

using System.Globalization;

namespace LeetCode.Algorithms.DesignSql;

/// <inheritdoc />
public sealed class DesignSqlDictionary : IDesignSql
{
    private const string NullValue = "<null>";

    private readonly Dictionary<string, Table> _nameToTableDictionary = [];

    /// <summary>
    ///     Initializes a new instance of the <see cref="DesignSqlDictionary" /> class.
    /// </summary>
    /// <param name="names">The table names.</param>
    /// <param name="columns">The column counts, where columns[i] is the number of columns of names[i].</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public DesignSqlDictionary(IList<string> names, IList<int> columns)
    {
        var n = names.Count;

        for (var i = 0; i < n; i++)
        {
            var name = names[i];
            var columnsCount = columns[i];

            _nameToTableDictionary.Add(name, new Table(columnsCount));
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1) amortized
    ///     Space complexity - O(c)
    /// </remarks>
    public bool Ins(string name, IList<string> row)
    {
        if (!_nameToTableDictionary.TryGetValue(name, out var table))
        {
            return false;
        }

        var cellsCount = row.Count;

        if (cellsCount == table.ColumnsCount)
        {
            table.Rows.Add(row);
            table.RowsCount++;

            return true;
        }

        return false;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public void Rmv(string name, int rowId)
    {
        if (!_nameToTableDictionary.TryGetValue(name, out var table))
        {
            return;
        }

        var row = GetRow(table, rowId);

        if (row is null)
        {
            return;
        }

        table.Rows[rowId - 1] = null;
        table.RowsCount--;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public string Sel(string name, int rowId, int columnId)
    {
        if (!_nameToTableDictionary.TryGetValue(name, out var table))
        {
            return NullValue;
        }

        var row = GetRow(table, rowId);

        if (row is null)
        {
            return NullValue;
        }

        var columnIndex = columnId - 1;

        if (columnIndex < 0 || columnIndex >= table.ColumnsCount)
        {
            return NullValue;
        }

        return row[columnIndex];
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(r * c), where r is the number of rows ever inserted
    ///     Space complexity - O(r * c)
    /// </remarks>
    public IList<string> Exp(string name)
    {
        if (!_nameToTableDictionary.TryGetValue(name, out var table))
        {
            return [];
        }

        var rows = table.Rows;
        var rowsCount = rows.Count;

        var result = new string[table.RowsCount];
        var resultIndex = 0;

        for (var i = 0; i < rowsCount; i++)
        {
            var row = rows[i];

            if (row is null)
            {
                continue;
            }

            var rowId = i + 1;
            var cells = string.Join(',', row);

            result[resultIndex] = string.Create(CultureInfo.InvariantCulture, $"{rowId},{cells}");
            resultIndex++;
        }

        return result;
    }

    /// <summary>
    ///     Gets the row with the specified id from the table.
    /// </summary>
    /// <param name="table">The table to look the row up in.</param>
    /// <param name="rowId">The 1-based id of the row.</param>
    /// <returns>The row, or <see langword="null" /> if it was never inserted or has been removed.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static IList<string>? GetRow(Table table, int rowId)
    {
        var rows = table.Rows;
        var rowIndex = rowId - 1;

        if (rowIndex < 0 || rowIndex >= rows.Count)
        {
            return null;
        }

        return rows[rowIndex];
    }

    private sealed class Table
    {
        public Table(int columnsCount)
        {
            ColumnsCount = columnsCount;
        }

        public int ColumnsCount { get; }

        public List<IList<string>?> Rows { get; } = [];

        public int RowsCount { get; set; }
    }
}
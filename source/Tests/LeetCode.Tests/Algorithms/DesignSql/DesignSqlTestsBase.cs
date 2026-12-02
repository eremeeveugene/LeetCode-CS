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

using LeetCode.Algorithms.DesignSql;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.DesignSql;

public abstract class DesignSqlTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void DesignSql_WithMixedOperations_ProcessesOperationsAccordingToSpecification(SqlScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.Names, scenario.Columns);

        // Act
        var operations = scenario.Operations;
        var operationsLength = operations.Length;

        var actualResult = new IOperationResult[operationsLength];

        for (var i = 0; i < operationsLength; i++)
        {
            var operation = operations[i];

            actualResult[i] = operation.Execute(solution);
        }

        // Assert
        Assert.AreSequenceEqual(expectedResult, actualResult);
    }

    protected abstract IDesignSql GetSolution(IList<string> names, IList<int> columns);

    private static IEnumerable<SqlScenario[]> GetScenarios()
    {
        yield return
        [
            new SqlScenario(
                ["one", "two", "three"],
                [2, 3, 1],
                [
                    new InsOperation("two", ["first", "second", "third"]),
                    new SelOperation("two", 1, 3),
                    new InsOperation("two", ["fourth", "fifth", "sixth"]),
                    new ExpOperation("two"),
                    new RmvOperation("two", 1),
                    new SelOperation("two", 2, 2),
                    new ExpOperation("two")
                ],
                [
                    new InsOperation.Result(true),
                    new SelOperation.Result("third"),
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["1,first,second,third", "2,fourth,fifth,sixth"]),
                    VoidOperationResult.Instance,
                    new SelOperation.Result("fifth"),
                    new ExpOperation.Result(["2,fourth,fifth,sixth"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["one", "two", "three"],
                [2, 3, 1],
                [
                    new InsOperation("two", ["first", "second", "third"]),
                    new SelOperation("two", 1, 3),
                    new RmvOperation("two", 1),
                    new SelOperation("two", 1, 2),
                    new InsOperation("two", ["fourth", "fifth"]),
                    new InsOperation("two", ["fourth", "fifth", "sixth"])
                ],
                [
                    new InsOperation.Result(true),
                    new SelOperation.Result("third"),
                    VoidOperationResult.Instance,
                    new SelOperation.Result("<null>"),
                    new InsOperation.Result(false),
                    new InsOperation.Result(true)
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["a"],
                [1],
                [
                    new InsOperation("b", ["x"]),
                    new RmvOperation("b", 1),
                    new SelOperation("b", 1, 1),
                    new ExpOperation("b"),
                    new ExpOperation("a")
                ],
                [
                    new InsOperation.Result(false),
                    VoidOperationResult.Instance,
                    new SelOperation.Result("<null>"),
                    new ExpOperation.Result([]),
                    new ExpOperation.Result([])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["users"],
                [2],
                [new ExpOperation("users"), new InsOperation("users", ["alice", "bob"]), new ExpOperation("users")],
                [new ExpOperation.Result([]), new InsOperation.Result(true), new ExpOperation.Result(["1,alice,bob"])])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [
                    new InsOperation("t", ["a"]),
                    new RmvOperation("t", 1),
                    new InsOperation("t", ["b"]),
                    new ExpOperation("t"),
                    new SelOperation("t", 1, 1),
                    new SelOperation("t", 2, 1)
                ],
                [
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["2,b"]),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("b")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [2],
                [new InsOperation("t", ["a", "b"]), new RmvOperation("t", 5), new RmvOperation("t", 2), new ExpOperation("t")],
                [new InsOperation.Result(true), VoidOperationResult.Instance, VoidOperationResult.Instance, new ExpOperation.Result(["1,a,b"])])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [
                    new InsOperation("t", ["a"]),
                    new InsOperation("t", ["b"]),
                    new RmvOperation("t", 1),
                    new RmvOperation("t", 1),
                    new ExpOperation("t"),
                    new InsOperation("t", ["c"]),
                    new ExpOperation("t")
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["2,b"]),
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["2,b", "3,c"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [3],
                [
                    new InsOperation("t", ["x", "y", "z"]),
                    new SelOperation("t", 1, 0),
                    new SelOperation("t", 1, 4),
                    new SelOperation("t", 1, 1),
                    new SelOperation("t", 1, 3)
                ],
                [
                    new InsOperation.Result(true),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("x"),
                    new SelOperation.Result("z")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [
                    new InsOperation("t", ["x"]),
                    new SelOperation("t", 0, 1),
                    new SelOperation("t", 2, 1),
                    new RmvOperation("t", 0),
                    new ExpOperation("t")
                ],
                [
                    new InsOperation.Result(true),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("<null>"),
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["1,x"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [2],
                [
                    new InsOperation("t", ["a", "b", "c"]),
                    new InsOperation("t", ["a"]),
                    new ExpOperation("t"),
                    new InsOperation("t", ["a", "b"]),
                    new ExpOperation("t")
                ],
                [
                    new InsOperation.Result(false),
                    new InsOperation.Result(false),
                    new ExpOperation.Result([]),
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["1,a,b"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["a", "b"],
                [1, 2],
                [
                    new InsOperation("a", ["x"]),
                    new InsOperation("b", ["y", "z"]),
                    new InsOperation("a", ["w"]),
                    new ExpOperation("a"),
                    new ExpOperation("b"),
                    new RmvOperation("b", 1),
                    new ExpOperation("a"),
                    new ExpOperation("b")
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["1,x", "2,w"]),
                    new ExpOperation.Result(["1,y,z"]),
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["1,x", "2,w"]),
                    new ExpOperation.Result([])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["a", "b"],
                [1, 2],
                [new InsOperation("a", ["p", "q"]), new InsOperation("b", ["p", "q"]), new SelOperation("a", 1, 1), new SelOperation("b", 1, 2)],
                [new InsOperation.Result(false), new InsOperation.Result(true), new SelOperation.Result("<null>"), new SelOperation.Result("q")])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [
                    new InsOperation("t", ["a"]),
                    new InsOperation("t", ["b"]),
                    new InsOperation("t", ["c"]),
                    new RmvOperation("t", 2),
                    new ExpOperation("t"),
                    new SelOperation("t", 2, 1),
                    new SelOperation("t", 3, 1)
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["1,a", "3,c"]),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("c")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [
                    new InsOperation("t", ["a"]),
                    new InsOperation("t", ["b"]),
                    new RmvOperation("t", 1),
                    new RmvOperation("t", 2),
                    new ExpOperation("t"),
                    new InsOperation("t", ["c"]),
                    new ExpOperation("t")
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ExpOperation.Result([]),
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["3,c"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["wide"],
                [10],
                [
                    new InsOperation("wide", ["a", "b", "c", "d", "e", "f", "g", "h", "i", "j"]),
                    new SelOperation("wide", 1, 10),
                    new SelOperation("wide", 1, 11),
                    new ExpOperation("wide")
                ],
                [
                    new InsOperation.Result(true),
                    new SelOperation.Result("j"),
                    new SelOperation.Result("<null>"),
                    new ExpOperation.Result(["1,a,b,c,d,e,f,g,h,i,j"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [2],
                [
                    new InsOperation("t", ["same", "same"]),
                    new InsOperation("t", ["same", "same"]),
                    new ExpOperation("t"),
                    new SelOperation("t", 2, 1)
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["1,same,same", "2,same,same"]),
                    new SelOperation.Result("same")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [new InsOperation("t", ["a"]), new RmvOperation("x", 1), new ExpOperation("t"), new SelOperation("x", 1, 1)],
                [
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["1,a"]),
                    new SelOperation.Result("<null>")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["ab", "abc"],
                [1, 1],
                [
                    new InsOperation("ab", ["x"]),
                    new InsOperation("abc", ["y"]),
                    new InsOperation("abc", ["z"]),
                    new SelOperation("ab", 2, 1),
                    new SelOperation("abc", 2, 1),
                    new ExpOperation("ab")
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("z"),
                    new ExpOperation.Result(["1,x"])
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [
                    new InsOperation("t", ["a"]),
                    new InsOperation("t", ["b"]),
                    new InsOperation("t", ["c"]),
                    new InsOperation("t", ["d"]),
                    new InsOperation("t", ["e"]),
                    new InsOperation("t", ["f"]),
                    new InsOperation("t", ["g"]),
                    new InsOperation("t", ["h"]),
                    new InsOperation("t", ["i"]),
                    new InsOperation("t", ["j"]),
                    new RmvOperation("t", 5),
                    new ExpOperation("t"),
                    new SelOperation("t", 10, 1)
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["1,a", "2,b", "3,c", "4,d", "6,f", "7,g", "8,h", "9,i", "10,j"]),
                    new SelOperation.Result("j")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [2],
                [
                    new InsOperation("t", ["a", "b"]),
                    new RmvOperation("t", 1),
                    new InsOperation("t", ["c", "d"]),
                    new RmvOperation("t", 2),
                    new InsOperation("t", ["e", "f"]),
                    new ExpOperation("t"),
                    new SelOperation("t", 3, 2),
                    new SelOperation("t", 1, 1),
                    new SelOperation("t", 2, 2)
                ],
                [
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new InsOperation.Result(true),
                    new ExpOperation.Result(["3,e,f"]),
                    new SelOperation.Result("f"),
                    new SelOperation.Result("<null>"),
                    new SelOperation.Result("<null>")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["x", "y", "z"],
                [1, 2, 3],
                [
                    new InsOperation("z", ["a", "b", "c"]),
                    new InsOperation("y", ["d", "e"]),
                    new InsOperation("x", ["f"]),
                    new InsOperation("z", ["g", "h", "i"]),
                    new RmvOperation("z", 1),
                    new ExpOperation("x"),
                    new ExpOperation("y"),
                    new ExpOperation("z"),
                    new SelOperation("z", 2, 3)
                ],
                [
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    new InsOperation.Result(true),
                    VoidOperationResult.Instance,
                    new ExpOperation.Result(["1,f"]),
                    new ExpOperation.Result(["1,d,e"]),
                    new ExpOperation.Result(["2,g,h,i"]),
                    new SelOperation.Result("i")
                ])
        ];

        yield return
        [
            new SqlScenario(
                ["t"],
                [1],
                [new SelOperation("t", 1, 1), new RmvOperation("t", 1), new InsOperation("t", ["a"]), new SelOperation("t", 1, 1)],
                [new SelOperation.Result("<null>"), VoidOperationResult.Instance, new InsOperation.Result(true), new SelOperation.Result("a")])
        ];
    }

    public sealed class SqlScenario : IScenario<IDesignSql>
    {
        public SqlScenario(string[] names, int[] columns, IOperation<IDesignSql>[] operations, IOperationResult[] operationResults)
        {
            Names = names;
            Columns = columns;
            Operations = operations;
            OperationResults = operationResults;
        }

        public string[] Names { get; }

        public int[] Columns { get; }

        public IOperation<IDesignSql>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class InsOperation : IOperation<IDesignSql>
    {
        private readonly string _name;
        private readonly string[] _row;

        public InsOperation(string name, string[] row)
        {
            _name = name;
            _row = row;
        }

        public IOperationResult Execute(IDesignSql designSql)
        {
            var inserted = designSql.Ins(_name, _row);

            return new Result(inserted);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly bool _inserted;

            public Result(bool inserted)
            {
                _inserted = inserted;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _inserted == other._inserted;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_inserted);
            }
        }
    }

    private sealed class RmvOperation : IOperation<IDesignSql>
    {
        private readonly string _name;
        private readonly int _rowId;

        public RmvOperation(string name, int rowId)
        {
            _name = name;
            _rowId = rowId;
        }

        public IOperationResult Execute(IDesignSql designSql)
        {
            designSql.Rmv(_name, _rowId);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class SelOperation : IOperation<IDesignSql>
    {
        private readonly int _columnId;
        private readonly string _name;
        private readonly int _rowId;

        public SelOperation(string name, int rowId, int columnId)
        {
            _name = name;
            _rowId = rowId;
            _columnId = columnId;
        }

        public IOperationResult Execute(IDesignSql designSql)
        {
            var value = designSql.Sel(_name, _rowId, _columnId);

            return new Result(value);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly string _value;

            public Result(string value)
            {
                _value = value;
            }

            public bool Equals(Result? other)
            {
                return other is not null && string.Equals(_value, other._value, StringComparison.Ordinal);
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return StringComparer.Ordinal.GetHashCode(_value);
            }
        }
    }

    private sealed class ExpOperation : IOperation<IDesignSql>
    {
        private readonly string _name;

        public ExpOperation(string name)
        {
            _name = name;
        }

        public IOperationResult Execute(IDesignSql designSql)
        {
            var rows = designSql.Exp(_name);

            var rowsArray = new string[rows.Count];

            rows.CopyTo(rowsArray, 0);

            return new Result(rowsArray);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly string[] _rows;

            public Result(string[] rows)
            {
                _rows = rows;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _rows.AsSpan().SequenceEqual(other._rows);
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                var hashCode = new HashCode();

                var rowsLength = _rows.Length;

                for (var i = 0; i < rowsLength; i++)
                {
                    var row = _rows[i];

                    hashCode.Add(row, StringComparer.Ordinal);
                }

                return hashCode.ToHashCode();
            }
        }
    }
}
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

using LeetCode.Algorithms.FlattenNestedListIterator;
using LeetCode.Core.Models;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.FlattenNestedListIterator;

public abstract class NestedIteratorTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void NestedIterator_WithMixedOperations_ProcessesOperationsAccordingToSpecification(NestedIteratorScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.NestedList);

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

    protected abstract INestedIterator GetSolution(IList<NestedInteger> nestedList);

    private static IEnumerable<NestedIteratorScenario[]> GetScenarios()
    {
        yield return
        [
            new NestedIteratorScenario(
                [new([new(1), new(1)]), new(2), new([new(1), new(1)])],
                [
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(2),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(1), new([new(4), new([new(6)])])],
                [
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(4),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(6),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([])],
                [new HasNextOperation()],
                [new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([]), new([]), new([])],
                [new HasNextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(false), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new([new([])])])],
                [new HasNextOperation()],
                [new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(7)],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(true), new NextOperation.Result(7), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new([new([new(5)])])])],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(true), new NextOperation.Result(5), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([]), new([new(1), new([new(2), new(3)])]), new([]), new([new(3)])],
                [
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(2),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(1), new(2), new(3)],
                [new NextOperation(), new NextOperation(), new NextOperation(), new HasNextOperation()],
                [new NextOperation.Result(1), new NextOperation.Result(2), new NextOperation.Result(3), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([]), new(1)],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(true), new NextOperation.Result(1), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(1), new([])],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation(), new HasNextOperation()],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(false),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(0)],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(true), new NextOperation.Result(0), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(-1), new([new(-2), new([new(-3)])])],
                [new NextOperation(), new NextOperation(), new NextOperation(), new HasNextOperation()],
                [new NextOperation.Result(-1), new NextOperation.Result(-2), new NextOperation.Result(-3), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(1000000), new([new(-1000000)])],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1000000),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(-1000000),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(8), new(9)],
                [
                    new HasNextOperation(),
                    new HasNextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new HasNextOperation.Result(true),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(8),
                    new HasNextOperation.Result(true),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(9),
                    new HasNextOperation.Result(false),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new([new(1), new(2)]), new(3)]), new(4)],
                [new NextOperation(), new NextOperation(), new NextOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new(1), new([])]), new([new([]), new(2)])],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(2),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new(1), new([new(2), new([new(3), new([new(4), new([new(5)])])])])],
                [new NextOperation(), new NextOperation(), new NextOperation(), new NextOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new NextOperation.Result(5),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new([new([new([new(1)]), new(2)]), new(3)]), new(4)]), new(5)],
                [
                    new HasNextOperation(),
                    new NextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(5),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new(10), new(20)]), new([new(30), new(40)])],
                [new NextOperation(), new NextOperation(), new HasNextOperation(), new NextOperation()],
                [new NextOperation.Result(10), new NextOperation.Result(20), new HasNextOperation.Result(true), new NextOperation.Result(30)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([]), new([new([]), new([])]), new(6), new([new([new([])])])],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(true), new NextOperation.Result(6), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new(3)]), new([new(3)]), new([new(3)])],
                [
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new NestedIteratorScenario(
                [new([new(1), new([]), new(2)]), new([new([]), new([new(3)])]), new([])],
                [
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new NextOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(2),
                    new HasNextOperation.Result(true),
                    new NextOperation.Result(3),
                    new HasNextOperation.Result(false)
                ])
        ];
    }

    public sealed class NestedIteratorScenario : IScenario<INestedIterator>
    {
        public NestedIteratorScenario(
            IList<NestedInteger> nestedList,
            IOperation<INestedIterator>[] operations,
            IOperationResult[] operationResults)
        {
            NestedList = nestedList;
            Operations = operations;
            OperationResults = operationResults;
        }

        public IList<NestedInteger> NestedList { get; }

        public IOperation<INestedIterator>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class HasNextOperation : IOperation<INestedIterator>
    {
        public IOperationResult Execute(INestedIterator nestedIterator)
        {
            var hasNext = nestedIterator.HasNext();

            return new Result(hasNext);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly bool _hasNext;

            public Result(bool hasNext)
            {
                _hasNext = hasNext;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _hasNext == other._hasNext;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_hasNext);
            }
        }
    }

    private sealed class NextOperation : IOperation<INestedIterator>
    {
        public IOperationResult Execute(INestedIterator nestedIterator)
        {
            var value = nestedIterator.Next();

            return new Result(value);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _value;

            public Result(int value)
            {
                _value = value;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _value == other._value;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_value);
            }
        }
    }
}
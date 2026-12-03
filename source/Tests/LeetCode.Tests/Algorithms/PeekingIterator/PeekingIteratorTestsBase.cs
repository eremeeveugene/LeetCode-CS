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

using LeetCode.Algorithms.PeekingIterator;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.PeekingIterator;

public abstract class PeekingIteratorTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void PeekingIterator_WithMixedOperations_ProcessesOperationsAccordingToSpecification(PeekingIteratorScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var nums = scenario.Nums;

        using var iterator = ((IEnumerable<int>)nums).GetEnumerator();

        iterator.MoveNext();

        var solution = GetSolution(iterator);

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

    protected abstract IPeekingIterator GetSolution(IEnumerator<int> iterator);

    private static IEnumerable<PeekingIteratorScenario[]> GetScenarios()
    {
        yield return
        [
            new PeekingIteratorScenario(
                [1, 2, 3],
                [new NextOperation(), new PeekOperation(), new NextOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(2),
                    new ValueOperation.Result(2),
                    new ValueOperation.Result(3),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [5],
                [new HasNextOperation(), new PeekOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(5),
                    new ValueOperation.Result(5),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [5],
                [new NextOperation(), new HasNextOperation()],
                [new ValueOperation.Result(5), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [1, 2],
                [new PeekOperation(), new PeekOperation(), new NextOperation(), new PeekOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(2),
                    new ValueOperation.Result(2),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [7, 8, 9, 10],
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
                    new ValueOperation.Result(7),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(8),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(9),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(10),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [4, 4, 4],
                [
                    new PeekOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new ValueOperation.Result(4),
                    new ValueOperation.Result(4),
                    new ValueOperation.Result(4),
                    new ValueOperation.Result(4),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(4),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [0, -1, -2],
                [new NextOperation(), new NextOperation(), new PeekOperation(), new HasNextOperation()],
                [new ValueOperation.Result(0), new ValueOperation.Result(-1), new ValueOperation.Result(-2), new HasNextOperation.Result(true)])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [1000, 1],
                [new PeekOperation(), new HasNextOperation(), new NextOperation(), new PeekOperation(), new HasNextOperation()],
                [
                    new ValueOperation.Result(1000),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(1000),
                    new ValueOperation.Result(1),
                    new HasNextOperation.Result(true)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [3, 1, 4, 1, 5],
                [
                    new NextOperation(),
                    new NextOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new ValueOperation.Result(3),
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(4),
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(5),
                    new ValueOperation.Result(5),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [10, 20, 30],
                [new HasNextOperation(), new HasNextOperation(), new PeekOperation(), new HasNextOperation()],
                [
                    new HasNextOperation.Result(true),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(10),
                    new HasNextOperation.Result(true)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [2, 3],
                [new NextOperation(), new HasNextOperation(), new NextOperation(), new HasNextOperation(), new HasNextOperation()],
                [
                    new ValueOperation.Result(2),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(3),
                    new HasNextOperation.Result(false),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [9, 8, 7, 6],
                [
                    new PeekOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new ValueOperation.Result(9),
                    new ValueOperation.Result(9),
                    new ValueOperation.Result(8),
                    new ValueOperation.Result(8),
                    new ValueOperation.Result(7),
                    new ValueOperation.Result(7),
                    new ValueOperation.Result(6),
                    new ValueOperation.Result(6),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [42],
                [new PeekOperation(), new PeekOperation(), new PeekOperation(), new HasNextOperation()],
                [new ValueOperation.Result(42), new ValueOperation.Result(42), new ValueOperation.Result(42), new HasNextOperation.Result(true)])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [1, 2, 3, 4, 5, 6],
                [new NextOperation(), new NextOperation(), new NextOperation(), new HasNextOperation(), new PeekOperation()],
                [
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(2),
                    new ValueOperation.Result(3),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(4)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [-5, 0, 5],
                [
                    new PeekOperation(),
                    new NextOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new ValueOperation.Result(-5),
                    new ValueOperation.Result(-5),
                    new ValueOperation.Result(0),
                    new ValueOperation.Result(5),
                    new ValueOperation.Result(5),
                    new ValueOperation.Result(5),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [1, 1],
                [new NextOperation(), new PeekOperation(), new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(1),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(1),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [100, 200, 300, 400],
                [new PeekOperation(), new NextOperation(), new NextOperation(), new PeekOperation(), new NextOperation(), new PeekOperation()],
                [
                    new ValueOperation.Result(100),
                    new ValueOperation.Result(100),
                    new ValueOperation.Result(200),
                    new ValueOperation.Result(300),
                    new ValueOperation.Result(300),
                    new ValueOperation.Result(400)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [6, 5],
                [
                    new HasNextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(6),
                    new ValueOperation.Result(6),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(5),
                    new ValueOperation.Result(5),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [11, 22, 33],
                [new NextOperation(), new NextOperation(), new NextOperation(), new HasNextOperation()],
                [new ValueOperation.Result(11), new ValueOperation.Result(22), new ValueOperation.Result(33), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [0],
                [new HasNextOperation(), new NextOperation(), new HasNextOperation()],
                [new HasNextOperation.Result(true), new ValueOperation.Result(0), new HasNextOperation.Result(false)])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [1, 3, 5, 7, 9],
                [
                    new PeekOperation(),
                    new NextOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new HasNextOperation(),
                    new NextOperation(),
                    new NextOperation(),
                    new PeekOperation(),
                    new NextOperation(),
                    new HasNextOperation()
                ],
                [
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(3),
                    new ValueOperation.Result(5),
                    new HasNextOperation.Result(true),
                    new ValueOperation.Result(5),
                    new ValueOperation.Result(7),
                    new ValueOperation.Result(9),
                    new ValueOperation.Result(9),
                    new HasNextOperation.Result(false)
                ])
        ];

        yield return
        [
            new PeekingIteratorScenario(
                [8, 0, 8],
                [new NextOperation(), new PeekOperation(), new NextOperation(), new PeekOperation(), new HasNextOperation()],
                [
                    new ValueOperation.Result(8),
                    new ValueOperation.Result(0),
                    new ValueOperation.Result(0),
                    new ValueOperation.Result(8),
                    new HasNextOperation.Result(true)
                ])
        ];
    }

    public sealed class PeekingIteratorScenario : IScenario<IPeekingIterator>
    {
        public PeekingIteratorScenario(int[] nums, IOperation<IPeekingIterator>[] operations, IOperationResult[] operationResults)
        {
            Nums = nums;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int[] Nums { get; }

        public IOperation<IPeekingIterator>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    protected abstract class ValueOperation : IOperation<IPeekingIterator>
    {
        public abstract IOperationResult Execute(IPeekingIterator peekingIterator);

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

    private sealed class PeekOperation : ValueOperation
    {
        public override IOperationResult Execute(IPeekingIterator peekingIterator)
        {
            var value = peekingIterator.Peek();

            return new Result(value);
        }
    }

    private sealed class NextOperation : ValueOperation
    {
        public override IOperationResult Execute(IPeekingIterator peekingIterator)
        {
            var value = peekingIterator.Next();

            return new Result(value);
        }
    }

    private sealed class HasNextOperation : IOperation<IPeekingIterator>
    {
        public IOperationResult Execute(IPeekingIterator peekingIterator)
        {
            var hasNext = peekingIterator.HasNext();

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
}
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

using LeetCode.Algorithms.SmallestNumberInInfiniteSet;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.SmallestNumberInInfiniteSet;

public abstract class SmallestInfiniteSetTestsBase<T> where T : ISmallestInfiniteSet, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void SmallestInfiniteSet_WithMixedOperations_ProcessesOperationsAccordingToSpecification(IScenario<ISmallestInfiniteSet> scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = new T();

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

    private static IEnumerable<IScenario<ISmallestInfiniteSet>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5)
                ])
        ];

        yield return [new Scenario<ISmallestInfiniteSet>([new PopSmallestOperation()], [new PopSmallestOperation.Result(1)])];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5)
                ])
        ];

        yield return [new Scenario<ISmallestInfiniteSet>([new AddBackOperation(1)], [VoidOperationResult.Instance])];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [new AddBackOperation(1), new AddBackOperation(5), new PopSmallestOperation(), new PopSmallestOperation()],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(3),
                    new AddBackOperation(1),
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(5),
                    new AddBackOperation(3),
                    new AddBackOperation(4),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5),
                    new PopSmallestOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [new AddBackOperation(1000), new PopSmallestOperation(), new PopSmallestOperation()],
                [VoidOperationResult.Instance, new PopSmallestOperation.Result(1), new PopSmallestOperation.Result(2)])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new AddBackOperation(2),
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(4),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new AddBackOperation(3),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(2),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new AddBackOperation(3),
                    new AddBackOperation(2),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(6),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5),
                    new PopSmallestOperation.Result(6),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(6),
                    new PopSmallestOperation.Result(7)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(3),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new AddBackOperation(1),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new AddBackOperation(3),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new AddBackOperation(3),
                    new AddBackOperation(5),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(5),
                    new PopSmallestOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(7),
                    new AddBackOperation(9),
                    new AddBackOperation(8),
                    new AddBackOperation(10),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    new PopSmallestOperation.Result(4),
                    new PopSmallestOperation.Result(5),
                    new PopSmallestOperation.Result(6),
                    new PopSmallestOperation.Result(7),
                    new PopSmallestOperation.Result(8),
                    new PopSmallestOperation.Result(9),
                    new PopSmallestOperation.Result(10),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(7),
                    new PopSmallestOperation.Result(8),
                    new PopSmallestOperation.Result(9),
                    new PopSmallestOperation.Result(10),
                    new PopSmallestOperation.Result(11)
                ])
        ];

        yield return
        [
            new Scenario<ISmallestInfiniteSet>(
                [
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new AddBackOperation(2),
                    new PopSmallestOperation(),
                    new PopSmallestOperation(),
                    new AddBackOperation(1),
                    new PopSmallestOperation()
                ],
                [
                    new PopSmallestOperation.Result(1),
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(3),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(2),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(2),
                    new PopSmallestOperation.Result(4),
                    VoidOperationResult.Instance,
                    new PopSmallestOperation.Result(1)
                ])
        ];
    }

    private sealed class AddBackOperation : IOperation<ISmallestInfiniteSet>
    {
        private readonly int _num;

        public AddBackOperation(int num)
        {
            _num = num;
        }

        public IOperationResult Execute(ISmallestInfiniteSet smallestInfiniteSet)
        {
            smallestInfiniteSet.AddBack(_num);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class PopSmallestOperation : IOperation<ISmallestInfiniteSet>
    {
        public IOperationResult Execute(ISmallestInfiniteSet smallestInfiniteSet)
        {
            var smallestNumber = smallestInfiniteSet.PopSmallest();

            return new Result(smallestNumber);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _smallestNumber;

            public Result(int smallestNumber)
            {
                _smallestNumber = smallestNumber;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _smallestNumber == other._smallestNumber;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_smallestNumber);
            }
        }
    }
}
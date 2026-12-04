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

using LeetCode.Algorithms.MinStack;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.MinStack;

public abstract class MinStackTestsBase<T> where T : IMinStack, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void MinStack_WithMixedOperations_ProcessesOperationsAccordingToSpecification(IScenario<IMinStack> scenario)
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

    private static IEnumerable<IScenario<IMinStack>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(-2),
                    new PushOperation(0),
                    new PushOperation(-3),
                    new GetMinOperation(),
                    new PopOperation(),
                    new TopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-3),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(0),
                    new ValueOperation.Result(-2)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [new PushOperation(5), new TopOperation(), new GetMinOperation()],
                [VoidOperationResult.Instance, new ValueOperation.Result(5), new ValueOperation.Result(5)])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(3),
                    new PushOperation(5),
                    new GetMinOperation(),
                    new PushOperation(2),
                    new PushOperation(1),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(0), new PushOperation(1), new PushOperation(0), new GetMinOperation(), new PopOperation(), new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(0),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(5),
                    new PushOperation(4),
                    new PushOperation(3),
                    new PushOperation(2),
                    new PushOperation(1),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3),
                    new ValueOperation.Result(3)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(1),
                    new PushOperation(2),
                    new PushOperation(3),
                    new PushOperation(4),
                    new PushOperation(5),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new PopOperation(),
                    new TopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(5),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3),
                    new ValueOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(2147483647),
                    new PushOperation(-2147483648),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-2147483648),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(2147483647),
                    new ValueOperation.Result(2147483647)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(-1),
                    new PushOperation(-5),
                    new PushOperation(-3),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-5),
                    new ValueOperation.Result(-3),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-5),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(7),
                    new PushOperation(7),
                    new PushOperation(7),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new TopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(7),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(7),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(7),
                    new ValueOperation.Result(7)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [new PushOperation(10), new PopOperation(), new PushOperation(20), new TopOperation(), new GetMinOperation()],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(20),
                    new ValueOperation.Result(20)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [new PushOperation(2), new PushOperation(1), new PopOperation(), new PushOperation(3), new GetMinOperation(), new TopOperation()],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(2),
                    new ValueOperation.Result(3)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [new PushOperation(0), new GetMinOperation(), new TopOperation()],
                [VoidOperationResult.Instance, new ValueOperation.Result(0), new ValueOperation.Result(0)])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(4),
                    new GetMinOperation(),
                    new PushOperation(6),
                    new GetMinOperation(),
                    new PushOperation(3),
                    new GetMinOperation(),
                    new PushOperation(8),
                    new GetMinOperation(),
                    new PopOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(4),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(4),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(3),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(4),
                    new ValueOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(-2),
                    new PushOperation(0),
                    new PushOperation(-1),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-2),
                    new ValueOperation.Result(-1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-2),
                    new ValueOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(512),
                    new PushOperation(-1024),
                    new PushOperation(-1024),
                    new PushOperation(512),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1024),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1024),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(512)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(1),
                    new PushOperation(2),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1),
                    new ValueOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(2),
                    new PushOperation(0),
                    new PushOperation(3),
                    new PushOperation(0),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(0),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(0),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(0),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(85),
                    new PushOperation(-99),
                    new PushOperation(67),
                    new GetMinOperation(),
                    new PushOperation(-27),
                    new PushOperation(-97),
                    new GetMinOperation(),
                    new PopOperation(),
                    new PopOperation(),
                    new PopOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-99),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-99),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(85),
                    new ValueOperation.Result(85)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(100),
                    new PushOperation(50),
                    new PushOperation(75),
                    new PushOperation(25),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(25),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(50),
                    new ValueOperation.Result(75),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(50),
                    new ValueOperation.Result(50),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(100)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(-1),
                    new PushOperation(1),
                    new PushOperation(0),
                    new GetMinOperation(),
                    new PopOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new TopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1),
                    new ValueOperation.Result(-1)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(3),
                    new PushOperation(1),
                    new PopOperation(),
                    new PopOperation(),
                    new PushOperation(5),
                    new PushOperation(4),
                    new GetMinOperation(),
                    new TopOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(4),
                    new ValueOperation.Result(4),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IMinStack>(
                [
                    new PushOperation(1),
                    new PushOperation(-1),
                    new PushOperation(1),
                    new PushOperation(-1),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation(),
                    new PopOperation(),
                    new GetMinOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(-1),
                    VoidOperationResult.Instance,
                    new ValueOperation.Result(1)
                ])
        ];
    }

    private sealed class PushOperation : IOperation<IMinStack>
    {
        private readonly int _value;

        public PushOperation(int value)
        {
            _value = value;
        }

        public IOperationResult Execute(IMinStack minStack)
        {
            minStack.Push(_value);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class PopOperation : IOperation<IMinStack>
    {
        public IOperationResult Execute(IMinStack minStack)
        {
            minStack.Pop();

            return VoidOperationResult.Instance;
        }
    }

    private abstract class ValueOperation : IOperation<IMinStack>
    {
        public abstract IOperationResult Execute(IMinStack minStack);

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

    private sealed class TopOperation : ValueOperation
    {
        public override IOperationResult Execute(IMinStack minStack)
        {
            var value = minStack.Top();

            return new Result(value);
        }
    }

    private sealed class GetMinOperation : ValueOperation
    {
        public override IOperationResult Execute(IMinStack minStack)
        {
            var value = minStack.GetMin();

            return new Result(value);
        }
    }
}
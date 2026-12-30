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

using LeetCode.Algorithms.TimeBasedKeyValueStore;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.TimeBasedKeyValueStore;

public abstract class TimeMapTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void TimeMap_WithMixedOperations_ProcessesOperationsAccordingToSpecification(TimeMapScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution();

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

    protected abstract ITimeMap GetSolution();

    private static IEnumerable<TimeMapScenario[]> GetScenarios()
    {
        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("foo", "bar", 1),
                    new GetOperation("foo", 1),
                    new GetOperation("foo", 3),
                    new SetOperation("foo", "bar2", 4),
                    new GetOperation("foo", 4),
                    new GetOperation("foo", 5)
                ],
                [
                    VoidOperationResult.Instance,
                    new GetOperation.Result("bar"),
                    new GetOperation.Result("bar"),
                    VoidOperationResult.Instance,
                    new GetOperation.Result("bar2"),
                    new GetOperation.Result("bar2")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("love", "high", 10),
                    new SetOperation("love", "low", 20),
                    new GetOperation("love", 5),
                    new GetOperation("love", 10),
                    new GetOperation("love", 15),
                    new GetOperation("love", 20),
                    new GetOperation("love", 25)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result(""),
                    new GetOperation.Result("high"),
                    new GetOperation.Result("high"),
                    new GetOperation.Result("low"),
                    new GetOperation.Result("low")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("robb", "talisa", 2),
                    new GetOperation("robb", 3),
                    new SetOperation("sansa", "tyrion", 3),
                    new SetOperation("sansa", "ramsay", 5),
                    new GetOperation("sansa", 5),
                    new GetOperation("sansa", 1),
                    new GetOperation("bran", 7)
                ],
                [
                    VoidOperationResult.Instance,
                    new GetOperation.Result("talisa"),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("ramsay"),
                    new GetOperation.Result(""),
                    new GetOperation.Result("")
                ])
        ];

        yield return [new TimeMapScenario([new GetOperation("foo", 1)], [new GetOperation.Result("")])];

        yield return
        [
            new TimeMapScenario(
                [new SetOperation("a", "b", 1), new GetOperation("a", 1)],
                [VoidOperationResult.Instance, new GetOperation.Result("b")])
        ];

        yield return
        [
            new TimeMapScenario(
                [new SetOperation("a", "b", 2), new GetOperation("a", 1)],
                [VoidOperationResult.Instance, new GetOperation.Result("")])
        ];

        yield return
        [
            new TimeMapScenario(
                [new SetOperation("a", "b", 1), new GetOperation("a", 10_000_000)],
                [VoidOperationResult.Instance, new GetOperation.Result("b")])
        ];

        yield return
        [
            new TimeMapScenario(
                [new SetOperation("a", "b", 10_000_000), new GetOperation("a", 9_999_999), new GetOperation("a", 10_000_000)],
                [VoidOperationResult.Instance, new GetOperation.Result(""), new GetOperation.Result("b")])
        ];

        yield return
        [
            new TimeMapScenario(
                [new SetOperation("a", "b", 1), new GetOperation("b", 1)],
                [VoidOperationResult.Instance, new GetOperation.Result("")])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "x", 1),
                    new SetOperation("b", "y", 2),
                    new GetOperation("a", 2),
                    new GetOperation("b", 2),
                    new GetOperation("b", 1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("x"),
                    new GetOperation.Result("y"),
                    new GetOperation.Result("")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "x", 1),
                    new SetOperation("a", "x", 2),
                    new SetOperation("a", "x", 3),
                    new GetOperation("a", 1),
                    new GetOperation("a", 2),
                    new GetOperation("a", 3)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("x"),
                    new GetOperation.Result("x"),
                    new GetOperation.Result("x")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "x", 1),
                    new SetOperation("a", "y", 2),
                    new SetOperation("a", "x", 3),
                    new GetOperation("a", 1),
                    new GetOperation("a", 2),
                    new GetOperation("a", 3),
                    new GetOperation("a", 4)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("x"),
                    new GetOperation.Result("y"),
                    new GetOperation.Result("x"),
                    new GetOperation.Result("x")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [new GetOperation("a", 5), new SetOperation("a", "x", 5), new GetOperation("a", 5), new GetOperation("a", 4)],
                [new GetOperation.Result(""), VoidOperationResult.Instance, new GetOperation.Result("x"), new GetOperation.Result("")])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "v1", 10),
                    new SetOperation("a", "v2", 20),
                    new SetOperation("a", "v3", 30),
                    new GetOperation("a", 9),
                    new GetOperation("a", 10),
                    new GetOperation("a", 19),
                    new GetOperation("a", 20),
                    new GetOperation("a", 29),
                    new GetOperation("a", 30),
                    new GetOperation("a", 31)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result(""),
                    new GetOperation.Result("v1"),
                    new GetOperation.Result("v1"),
                    new GetOperation.Result("v2"),
                    new GetOperation.Result("v2"),
                    new GetOperation.Result("v3"),
                    new GetOperation.Result("v3")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "v1", 10),
                    new SetOperation("a", "v2", 20),
                    new SetOperation("a", "v3", 30),
                    new SetOperation("a", "v4", 40),
                    new GetOperation("a", 9),
                    new GetOperation("a", 15),
                    new GetOperation("a", 25),
                    new GetOperation("a", 35),
                    new GetOperation("a", 45)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result(""),
                    new GetOperation.Result("v1"),
                    new GetOperation.Result("v2"),
                    new GetOperation.Result("v3"),
                    new GetOperation.Result("v4")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "v1", 1),
                    new SetOperation("a", "v2", 2),
                    new SetOperation("a", "v3", 3),
                    new SetOperation("a", "v4", 4),
                    new SetOperation("a", "v5", 5),
                    new GetOperation("a", 5),
                    new GetOperation("a", 4),
                    new GetOperation("a", 3),
                    new GetOperation("a", 2),
                    new GetOperation("a", 1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("v5"),
                    new GetOperation.Result("v4"),
                    new GetOperation.Result("v3"),
                    new GetOperation.Result("v2"),
                    new GetOperation.Result("v1")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "v1", 1),
                    new SetOperation("a", "v2", 10_000_000),
                    new GetOperation("a", 9_999_999),
                    new GetOperation("a", 10_000_000)
                ],
                [VoidOperationResult.Instance, VoidOperationResult.Instance, new GetOperation.Result("v1"), new GetOperation.Result("v2")])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("key", "1", 1),
                    new SetOperation("key1", "2", 2),
                    new SetOperation("key11", "3", 3),
                    new GetOperation("key", 3),
                    new GetOperation("key1", 3),
                    new GetOperation("key11", 3),
                    new GetOperation("key111", 3)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("1"),
                    new GetOperation.Result("2"),
                    new GetOperation.Result("3"),
                    new GetOperation.Result("")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "x", 1),
                    new SetOperation("b", "y", 2),
                    new SetOperation("a", "z", 3),
                    new SetOperation("b", "w", 4),
                    new GetOperation("a", 2),
                    new GetOperation("b", 3),
                    new GetOperation("a", 4),
                    new GetOperation("b", 4),
                    new GetOperation("b", 1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("x"),
                    new GetOperation.Result("y"),
                    new GetOperation.Result("z"),
                    new GetOperation.Result("w"),
                    new GetOperation.Result("")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [new SetOperation("value", "value", 7), new GetOperation("value", 6), new GetOperation("value", 7), new GetOperation("value", 8)],
                [VoidOperationResult.Instance, new GetOperation.Result(""), new GetOperation.Result("value"), new GetOperation.Result("value")])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "x", 1),
                    new GetOperation("a", 2),
                    new SetOperation("a", "y", 2),
                    new GetOperation("a", 2),
                    new SetOperation("a", "z", 3),
                    new GetOperation("a", 2),
                    new GetOperation("a", 3)
                ],
                [
                    VoidOperationResult.Instance,
                    new GetOperation.Result("x"),
                    VoidOperationResult.Instance,
                    new GetOperation.Result("y"),
                    VoidOperationResult.Instance,
                    new GetOperation.Result("y"),
                    new GetOperation.Result("z")
                ])
        ];

        yield return
        [
            new TimeMapScenario(
                [
                    new SetOperation("a", "a1", 5),
                    new SetOperation("b", "b1", 6),
                    new SetOperation("c", "c1", 7),
                    new SetOperation("a", "a2", 8),
                    new SetOperation("c", "c2", 9),
                    new GetOperation("a", 7),
                    new GetOperation("a", 8),
                    new GetOperation("b", 5),
                    new GetOperation("b", 9),
                    new GetOperation("c", 8),
                    new GetOperation("c", 9)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new GetOperation.Result("a1"),
                    new GetOperation.Result("a2"),
                    new GetOperation.Result(""),
                    new GetOperation.Result("b1"),
                    new GetOperation.Result("c1"),
                    new GetOperation.Result("c2")
                ])
        ];
    }

    public sealed class TimeMapScenario : IScenario<ITimeMap>
    {
        public TimeMapScenario(IOperation<ITimeMap>[] operations, IOperationResult[] operationResults)
        {
            Operations = operations;
            OperationResults = operationResults;
        }

        public IOperation<ITimeMap>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class GetOperation : IOperation<ITimeMap>
    {
        private readonly string _key;
        private readonly int _timestamp;

        public GetOperation(string key, int timestamp)
        {
            _key = key;
            _timestamp = timestamp;
        }

        public IOperationResult Execute(ITimeMap timeMap)
        {
            var value = timeMap.Get(_key, _timestamp);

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

    private sealed class SetOperation : IOperation<ITimeMap>
    {
        private readonly string _key;
        private readonly int _timestamp;
        private readonly string _value;

        public SetOperation(string key, string value, int timestamp)
        {
            _key = key;
            _value = value;
            _timestamp = timestamp;
        }

        public IOperationResult Execute(ITimeMap timeMap)
        {
            timeMap.Set(_key, _value, _timestamp);

            return VoidOperationResult.Instance;
        }
    }
}
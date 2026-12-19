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

using LeetCode.Algorithms.MapSumPairs;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.MapSumPairs;

public abstract class MapSumPairsTestsBase<T> where T : IMapSumPairs, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void MapSumPairs_WithMixedOperations_ProcessesOperationsAccordingToSpecification(IScenario<IMapSumPairs> scenario)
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

    private static IEnumerable<IScenario<IMapSumPairs>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<IMapSumPairs>(
                [new InsertOperation("apple", 3), new SumOperation("ap"), new InsertOperation("app", 2), new SumOperation("ap")],
                [VoidOperationResult.Instance, new SumOperation.Result(3), VoidOperationResult.Instance, new SumOperation.Result(5)])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("apple", 3),
                    new SumOperation("ap"),
                    new InsertOperation("app", 2),
                    new SumOperation("ap"),
                    new InsertOperation("apple", 5),
                    new InsertOperation("apple", 1),
                    new SumOperation("apple")
                ],
                [
                    VoidOperationResult.Instance,
                    new SumOperation.Result(3),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(5),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(1)
                ])
        ];

        yield return [new Scenario<IMapSumPairs>([new SumOperation("a")], [new SumOperation.Result(0)])];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [new InsertOperation("a", 1), new SumOperation("a"), new SumOperation("b"), new SumOperation("aa")],
                [VoidOperationResult.Instance, new SumOperation.Result(1), new SumOperation.Result(0), new SumOperation.Result(0)])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("abc", 10),
                    new InsertOperation("abd", 20),
                    new SumOperation("a"),
                    new SumOperation("ab"),
                    new SumOperation("abc"),
                    new SumOperation("abd"),
                    new SumOperation("abe")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(30),
                    new SumOperation.Result(30),
                    new SumOperation.Result(10),
                    new SumOperation.Result(20),
                    new SumOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [new InsertOperation("key", 5), new InsertOperation("key", 5), new SumOperation("k")],
                [VoidOperationResult.Instance, VoidOperationResult.Instance, new SumOperation.Result(5)])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("cat", 100),
                    new SumOperation("c"),
                    new InsertOperation("cat", 1),
                    new SumOperation("c"),
                    new SumOperation("ca")
                ],
                [
                    VoidOperationResult.Instance,
                    new SumOperation.Result(100),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(1),
                    new SumOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [new InsertOperation("ab", 7), new SumOperation("abc"), new SumOperation("ab")],
                [VoidOperationResult.Instance, new SumOperation.Result(0), new SumOperation.Result(7)])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("a", 1),
                    new InsertOperation("ab", 2),
                    new InsertOperation("abc", 3),
                    new InsertOperation("abcd", 4),
                    new SumOperation("a"),
                    new SumOperation("ab"),
                    new SumOperation("abc"),
                    new SumOperation("abcd"),
                    new SumOperation("abcde")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(10),
                    new SumOperation.Result(9),
                    new SumOperation.Result(7),
                    new SumOperation.Result(4),
                    new SumOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("apple", 3),
                    new InsertOperation("banana", 4),
                    new InsertOperation("cherry", 5),
                    new SumOperation("a"),
                    new SumOperation("b"),
                    new SumOperation("c"),
                    new SumOperation("d")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(3),
                    new SumOperation.Result(4),
                    new SumOperation.Result(5),
                    new SumOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("dog", 2),
                    new InsertOperation("door", 3),
                    new InsertOperation("dot", 4),
                    new SumOperation("do"),
                    new SumOperation("doo"),
                    new SumOperation("dog"),
                    new InsertOperation("door", 10),
                    new SumOperation("do")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(9),
                    new SumOperation.Result(3),
                    new SumOperation.Result(2),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(16)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("a", 1),
                    new InsertOperation("b", 2),
                    new InsertOperation("c", 3),
                    new SumOperation("a"),
                    new SumOperation("b"),
                    new SumOperation("c"),
                    new SumOperation("z")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(1),
                    new SumOperation.Result(2),
                    new SumOperation.Result(3),
                    new SumOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("zzz", 1000),
                    new InsertOperation("zz", 1000),
                    new InsertOperation("z", 1000),
                    new SumOperation("z"),
                    new SumOperation("zz"),
                    new SumOperation("zzz")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(3000),
                    new SumOperation.Result(2000),
                    new SumOperation.Result(1000)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new SumOperation("hello"),
                    new InsertOperation("hello", 8),
                    new SumOperation("hello"),
                    new SumOperation("hell"),
                    new SumOperation("help")
                ],
                [
                    new SumOperation.Result(0),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(8),
                    new SumOperation.Result(8),
                    new SumOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("x", 1),
                    new InsertOperation("x", 2),
                    new InsertOperation("x", 3),
                    new InsertOperation("x", 4),
                    new SumOperation("x")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("tea", 5),
                    new InsertOperation("ten", 6),
                    new SumOperation("te"),
                    new InsertOperation("tea", 1),
                    new SumOperation("te"),
                    new SumOperation("ten")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(11),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(7),
                    new SumOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("leetcode", 5),
                    new InsertOperation("leet", 3),
                    new InsertOperation("lee", 2),
                    new SumOperation("le"),
                    new SumOperation("leet"),
                    new SumOperation("leetc"),
                    new InsertOperation("lee", 7),
                    new SumOperation("l")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(10),
                    new SumOperation.Result(8),
                    new SumOperation.Result(5),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(15)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("car", 10),
                    new InsertOperation("card", 20),
                    new InsertOperation("care", 30),
                    new InsertOperation("cart", 40),
                    new SumOperation("car"),
                    new SumOperation("card"),
                    new SumOperation("carx"),
                    new InsertOperation("card", 1),
                    new SumOperation("car")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(100),
                    new SumOperation.Result(20),
                    new SumOperation.Result(0),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(81)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("abc", 1),
                    new InsertOperation("bcd", 2),
                    new SumOperation("b"),
                    new SumOperation("bc"),
                    new SumOperation("c"),
                    new InsertOperation("cde", 3),
                    new SumOperation("c")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(2),
                    new SumOperation.Result(2),
                    new SumOperation.Result(0),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(3)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("abcdefghijklmnopqrstuvwxyz", 26),
                    new SumOperation("abcdefghijklm"),
                    new SumOperation("abcdefghijklmnopqrstuvwxyz"),
                    new SumOperation("abcdefghijklmnopqrstuvwxyza"),
                    new SumOperation("b")
                ],
                [
                    VoidOperationResult.Instance,
                    new SumOperation.Result(26),
                    new SumOperation.Result(26),
                    new SumOperation.Result(0),
                    new SumOperation.Result(0)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("aa", 1),
                    new InsertOperation("aaa", 2),
                    new InsertOperation("aaaa", 3),
                    new SumOperation("aa"),
                    new SumOperation("aaa"),
                    new SumOperation("aaaa"),
                    new InsertOperation("aa", 10),
                    new SumOperation("a")
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new SumOperation.Result(6),
                    new SumOperation.Result(5),
                    new SumOperation.Result(3),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(15)
                ])
        ];

        yield return
        [
            new Scenario<IMapSumPairs>(
                [
                    new InsertOperation("apple", 3),
                    new SumOperation("ap"),
                    new InsertOperation("app", 2),
                    new SumOperation("ap"),
                    new InsertOperation("apple", 1),
                    new SumOperation("apple"),
                    new SumOperation("app")
                ],
                [
                    VoidOperationResult.Instance,
                    new SumOperation.Result(3),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(5),
                    VoidOperationResult.Instance,
                    new SumOperation.Result(1),
                    new SumOperation.Result(3)
                ])
        ];
    }

    private sealed class InsertOperation : IOperation<IMapSumPairs>
    {
        private readonly string _key;
        private readonly int _val;

        public InsertOperation(string key, int val)
        {
            _key = key;
            _val = val;
        }

        public IOperationResult Execute(IMapSumPairs mapSumPairs)
        {
            mapSumPairs.Insert(_key, _val);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class SumOperation : IOperation<IMapSumPairs>
    {
        private readonly string _prefix;

        public SumOperation(string prefix)
        {
            _prefix = prefix;
        }

        public IOperationResult Execute(IMapSumPairs mapSumPairs)
        {
            var sum = mapSumPairs.Sum(_prefix);

            return new Result(sum);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _sum;

            public Result(int sum)
            {
                _sum = sum;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _sum == other._sum;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_sum);
            }
        }
    }
}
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

using LeetCode.Algorithms.ImplementMagicDictionary;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.ImplementMagicDictionary;

public abstract class ImplementMagicDictionaryTestsBase<T> where T : IImplementMagicDictionary, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void ImplementMagicDictionary_WithMixedOperations_ProcessesOperationsAccordingToSpecification(
        IScenario<IImplementMagicDictionary> scenario)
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

    private static IEnumerable<IScenario<IImplementMagicDictionary>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["hello", "leetcode"]),
                    new SearchOperation("hello"),
                    new SearchOperation("hhllo"),
                    new SearchOperation("hell"),
                    new SearchOperation("leetcoded")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["hello", "hallo", "leetcode"]),
                    new SearchOperation("hello"),
                    new SearchOperation("hhllo"),
                    new SearchOperation("hell"),
                    new SearchOperation("leetcoded")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [new BuildDictOperation(["a"]), new SearchOperation("a"), new SearchOperation("b"), new SearchOperation("aa")],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [new BuildDictOperation(["a", "b"]), new SearchOperation("a"), new SearchOperation("b"), new SearchOperation("c")],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["abc"]),
                    new SearchOperation("abd"),
                    new SearchOperation("xbc"),
                    new SearchOperation("axc"),
                    new SearchOperation("abc"),
                    new SearchOperation("xyc")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["abc", "abd"]),
                    new SearchOperation("abc"),
                    new SearchOperation("abd"),
                    new SearchOperation("aec"),
                    new SearchOperation("aed"),
                    new SearchOperation("xyz")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["apple"]),
                    new SearchOperation("appla"),
                    new SearchOperation("bpple"),
                    new SearchOperation("apple"),
                    new SearchOperation("appl"),
                    new SearchOperation("apples")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["cat", "bat", "rat"]),
                    new SearchOperation("cat"),
                    new SearchOperation("hat"),
                    new SearchOperation("cot"),
                    new SearchOperation("cut"),
                    new SearchOperation("dog"),
                    new SearchOperation("ca")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [new BuildDictOperation(["hello"]), new SearchOperation("jello"), new SearchOperation("hellp"), new SearchOperation("hxllx")],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["ab", "abc"]),
                    new SearchOperation("ab"),
                    new SearchOperation("ac"),
                    new SearchOperation("abc"),
                    new SearchOperation("abd"),
                    new SearchOperation("abcd"),
                    new SearchOperation("bbc")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["leetcode"]),
                    new SearchOperation("leetcode"),
                    new SearchOperation("leetcodd"),
                    new SearchOperation("teetcode"),
                    new SearchOperation("leetcoed")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["aaaa", "aaab"]),
                    new SearchOperation("aaaa"),
                    new SearchOperation("aaab"),
                    new SearchOperation("aaac"),
                    new SearchOperation("aabb"),
                    new SearchOperation("abbb"),
                    new SearchOperation("baaa")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["abcd", "abce", "abcf"]),
                    new SearchOperation("abcd"),
                    new SearchOperation("abcg"),
                    new SearchOperation("abdd"),
                    new SearchOperation("bbcd"),
                    new SearchOperation("bacd")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["xyz"]),
                    new SearchOperation("xy"),
                    new SearchOperation("xyzz"),
                    new SearchOperation("xyy"),
                    new SearchOperation("zyz"),
                    new SearchOperation("xzz"),
                    new SearchOperation("zzz")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["hello", "world"]),
                    new SearchOperation("hello"),
                    new SearchOperation("world"),
                    new SearchOperation("worle"),
                    new SearchOperation("hellp"),
                    new SearchOperation("wello"),
                    new SearchOperation("jorld")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["mississippi"]),
                    new SearchOperation("mississippa"),
                    new SearchOperation("mississippi"),
                    new SearchOperation("nississippi"),
                    new SearchOperation("mississipp"),
                    new SearchOperation("missisippi")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["ab", "ba"]),
                    new SearchOperation("ab"),
                    new SearchOperation("aa"),
                    new SearchOperation("bb"),
                    new SearchOperation("ba"),
                    new SearchOperation("cc")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [new BuildDictOperation(["z"]), new SearchOperation("a"), new SearchOperation("z"), new SearchOperation("y")],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["code", "coke", "cove"]),
                    new SearchOperation("code"),
                    new SearchOperation("cole"),
                    new SearchOperation("cade"),
                    new SearchOperation("dove"),
                    new SearchOperation("coda"),
                    new SearchOperation("dada")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["abc", "bcd", "cde"]),
                    new SearchOperation("abd"),
                    new SearchOperation("bce"),
                    new SearchOperation("cdf"),
                    new SearchOperation("ace"),
                    new SearchOperation("bcd")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["apple", "apply", "ample"]),
                    new SearchOperation("apple"),
                    new SearchOperation("ample"),
                    new SearchOperation("amply"),
                    new SearchOperation("applx"),
                    new SearchOperation("bmple"),
                    new SearchOperation("apples")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IImplementMagicDictionary>(
                [
                    new BuildDictOperation(["judge"]),
                    new SearchOperation("judge"),
                    new SearchOperation("fudge"),
                    new SearchOperation("jedge"),
                    new SearchOperation("nudgg")
                ],
                [
                    VoidOperationResult.Instance,
                    new SearchOperation.Result(false),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(true),
                    new SearchOperation.Result(false)
                ])
        ];
    }

    private sealed class BuildDictOperation : IOperation<IImplementMagicDictionary>
    {
        private readonly string[] _dictionary;

        public BuildDictOperation(string[] dictionary)
        {
            _dictionary = dictionary;
        }

        public IOperationResult Execute(IImplementMagicDictionary implementMagicDictionary)
        {
            implementMagicDictionary.BuildDict(_dictionary);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class SearchOperation : IOperation<IImplementMagicDictionary>
    {
        private readonly string _searchWord;

        public SearchOperation(string searchWord)
        {
            _searchWord = searchWord;
        }

        public IOperationResult Execute(IImplementMagicDictionary implementMagicDictionary)
        {
            var isFound = implementMagicDictionary.Search(_searchWord);

            return new Result(isFound);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly bool _isFound;

            public Result(bool isFound)
            {
                _isFound = isFound;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _isFound == other._isFound;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_isFound);
            }
        }
    }
}
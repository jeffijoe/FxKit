using System.Collections;
using FluentAssertions;
using FxKit.Collections;

namespace FxKit.Tests.UnitTests.Collections;

public class InsertionOrderedDictionaryTests
{
    [Test]
    public void MaintainsInsertionOrderWhenEnumerated()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        IReadOnlyDictionary<int, string> source = mutableSource;

        source.Keys.Should().Equal(1, 2);
        source.Values.Should().Equal("One", "Two");
    }

    [Test]
    public void AccessesValuesByKey()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        IReadOnlyDictionary<int, string> source = mutableSource;

        source[1].Should().Be("One");
        source[2].Should().Be("Two");
    }

    [Test]
    public void ThrowsExceptionForNonExistentKey()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        IReadOnlyDictionary<int, string> source = mutableSource;

        FluentActions.Invoking(() => source[3]).Should().Throw<KeyNotFoundException>();
    }

    [Test]
    public void AddsNewKeyValuePair()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        mutableSource[69] = "Nice";

        mutableSource[69].Should().Be("Nice");
        mutableSource.Count.Should().Be(3);
    }

    [Test]
    public void RemovesKeyValuePair()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        mutableSource.Remove(2).Should().BeTrue();
        mutableSource.Count.Should().Be(1);
    }

    [Test]
    public void DoesNotRemoveNonExistentKeyValuePair()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        mutableSource.Remove(420).Should().BeFalse();
        mutableSource.Count.Should().Be(2);
    }

    [Test]
    public void ClearsAllKeyValuePairs()
    {
        var mutableSource = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        mutableSource.Clear();

        mutableSource.Count.Should().Be(0);
    }

    [Test]
    public void Enumeration()
    {
        IReadOnlyDictionary<int, string> source = new InsertionOrderedDictionary<int, string>
        {
            {
                1, "One"
            },
            {
                2, "Two"
            }
        };
        source.Select(x => x.Value).Should().Equal("One", "Two");
    }

    [Test]
    public void KeepsInsertionOrderAfterRemovingAndAdding()
    {
        // The inner dictionary puts 4 in the free slot that 2 leaves behind, so its own order is 1, 4, 3.
        var source = new InsertionOrderedDictionary<int, string>
        {
            [1] = "One",
            [2] = "Two",
            [3] = "Three"
        };

        source.Remove(2);
        source[4] = "Four";

        source.Select(x => x.Key).Should().Equal(1, 3, 4);
        source.Keys.Should().Equal(1, 3, 4);
        source.Values.Should().Equal("One", "Three", "Four");

        // These copy the items with `CopyTo` instead of enumerating them.
        source.ToList().Select(x => x.Key).Should().Equal(1, 3, 4);
        source.ToArray().Select(x => x.Key).Should().Equal(1, 3, 4);
        source.Values.ToList().Should().Equal("One", "Three", "Four");
        source.Values.ToArray().Should().Equal("One", "Three", "Four");

        // The non-generic enumerator is a separate member, so it can have a different order.
        var values = new List<object?>();
        foreach (var value in (IEnumerable)source.Values)
        {
            values.Add(value);
        }

        values.Should().Equal("One", "Three", "Four");
    }

    [Test]
    public void CopyTo_StartsAtTheIndex()
    {
        var source = new InsertionOrderedDictionary<int, string>
        {
            [1] = "One",
            [2] = "Two"
        };

        var pairs = new KeyValuePair<int, string>[4];
        source.CopyTo(pairs, arrayIndex: 1);
        pairs.Select(x => x.Key).Should().Equal(0, 1, 2, 0);

        var values = new string?[4];
        source.Values.CopyTo(values!, arrayIndex: 1);
        values.Should().Equal(null, "One", "Two", null);
    }

    [Test]
    public void CopyTo_ThrowsWithoutCopyingWhenTheItemsDoNotFit()
    {
        var source = new InsertionOrderedDictionary<int, string>
        {
            [1] = "One",
            [2] = "Two"
        };

        var pairs = new KeyValuePair<int, string>[2];
        source.Invoking(x => x.CopyTo(pairs, arrayIndex: 1)).Should().Throw<ArgumentException>();

        source.Invoking(x => x.CopyTo(pairs, arrayIndex: -1))
            .Should()
            .Throw<ArgumentOutOfRangeException>();

        pairs.Should().AllBeEquivalentTo(default(KeyValuePair<int, string>));

        var values = new string?[2];

        source.Invoking(x => x.Values.CopyTo(values!, arrayIndex: 1))
            .Should()
            .Throw<ArgumentException>();

        source.Invoking(x => x.Values.CopyTo(values!, arrayIndex: -1))
            .Should()
            .Throw<ArgumentOutOfRangeException>();

        values.Should().Equal(null, null);
    }

    [Test]
    public void RemovesPairOnlyWhenTheValueMatches()
    {
        var source = new InsertionOrderedDictionary<int, string>
        {
            [1] = "One"
        };

        source.Remove(new KeyValuePair<int, string>(key: 1, value: "Two")).Should().BeFalse();
        source.Should().ContainKey(1);

        source.Remove(new KeyValuePair<int, string>(key: 1, value: "One")).Should().BeTrue();
        source.Should().BeEmpty();
        source.Keys.Should().BeEmpty();
    }
}

namespace GdUnit4.Tests.Core.Extensions;

using GdUnit4.Core.Extensions;

using Godot;
using Godot.Collections;

using static Assertions;

[TestSuite]
public class GodotObjectExtensionsTest
{
    [TestCase]
    [RequireGodotRuntime]
    public static void DeepEqualsOnObject()
    {
        var items = new Array<Item>
        {
            new("ItemA", 10),
            new("ItemB", 20),
            new("ItemC", 30)
        };
        var player1 = new Player("Mage", 15, 75.0f, true, items);
        var player2 = new Player("Mage", 15, 75.0f, true, items);
        var player3 = new Player("Warrior", 20, 100.0f, true, items);
        var player4 = new Player("Mage", 15, 75.0f, true, new Array<Item>
        {
            new("ItemA", 10),
            new("ItemB", 20),
            new("ItemC", 31)
        });
        var player5 = new Player("Mage", 15, 75.0f, true, new Array<Item>
        {
            new("ItemA", 10),
            new("ItemB", 20),
            new("ItemC", 30)
        });

        AssertThat(GodotObjectExtensions.DeepEquals(player1, player2)).IsTrue();
        AssertThat(GodotObjectExtensions.DeepEquals(player1, player5)).IsTrue();
        // difference at name and health
        AssertThat(GodotObjectExtensions.DeepEquals(player1, player3)).IsFalse();
        // difference at items `ItemC`
        AssertThat(GodotObjectExtensions.DeepEquals(player1, player4)).IsFalse();
    }

    [TestCase]
    [RequireGodotRuntime]
    public static void DeepEqualsOnArray()
    {
        var items1 = new Array<Item>
        {
            new("ItemA", 10),
            new("ItemB", 20),
            new("ItemC", 30)
        };
        var items2 = new Array<Item>
        {
            new("ItemA", 10),
            new("ItemB", 20),
            new("ItemC", 30)
        };
        var items3 = new Array<Item>
        {
            new("ItemA", 10),
            new("ItemB", 20),
            new("ItemC", 33)
        };

        AssertThat(GodotObjectExtensions.DeepEquals(items1, items2)).IsTrue();
        AssertThat(GodotObjectExtensions.DeepEquals(items1, items3)).IsFalse();
    }

    [TestCase]
    [RequireGodotRuntime]
    public static void DeepEqualsOnDictionary()
    {
        var items1 = new Dictionary
        {
            { "ItemA", 10 },
            { "ItemB", 20 },
            { "ItemC", 30 },
            { "player", new Player("Mage", 15, 75.0f, true, []) }
        };
        var items2 = new Dictionary
        {
            { "ItemA", 10 },
            { "ItemB", 20 },
            { "ItemC", 30 },
            { "player", new Player("Mage", 15, 75.0f, true, []) }
        };
        var items3 = new Dictionary
        {
            { "ItemA", 10 },
            { "ItemB", 20 },
            { "ItemC", 30 },
            { "player", new Player("Mage", 15, 66.0f, true, []) }
        };
        var items4 = new Dictionary
        {
            { "ItemA", 10 },
            { "ItemB", 20 },
            { "ItemC", 33 },
            { "player", new Player("Mage", 15, 75.0f, true, []) }
        };

        AssertThat(GodotObjectExtensions.DeepEquals(items1, items2)).IsTrue();
        // difference on player
        AssertThat(GodotObjectExtensions.DeepEquals(items1, items3)).IsFalse();
        // difference on itemC
        AssertThat(GodotObjectExtensions.DeepEquals(items1, items4)).IsFalse();
    }

    [TestCase]
    public static void DeepEqualsComparesARepeatedValueAgain()
    {
        // each right side differs only where the left side repeats an earlier value
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { 1f, 1f }, new[] { 1f, 2f })).IsFalse();
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { true, true }, new[] { true, false })).IsFalse();
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { "a", "a" }, new[] { "a", "b" })).IsFalse();
        AssertThat(GodotObjectExtensions.DeepEquals(
            new[] { "a", "b", "c", "d", "a", "b", "c", "d" },
            new[] { "a", "b", "c", "d", "e", "f", "g", "h" })).IsFalse();
        AssertThat(GodotObjectExtensions.DeepEquals(
            new[] { new Pair(1, "x"), new Pair(1, "x") },
            new[] { new Pair(1, "x"), new Pair(2, "x") })).IsFalse();
    }

    [TestCase]
    public static void DeepEqualsOnEqualArraysWithRepeats()
    {
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { 1f, 1f, 2f }, new[] { 1f, 1f, 2f })).IsTrue();
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { "a", "a" }, new[] { "a", "a" })).IsTrue();
    }

    [TestCase]
    public static void DeepEqualsTerminatesOnACyclicGraph()
    {
        var left = new Link(1);
        left.Next = left;
        var same = new Link(1);
        same.Next = same;
        var other = new Link(2);
        other.Next = other;

        AssertThat(GodotObjectExtensions.DeepEquals(left, same)).IsTrue();
        AssertThat(GodotObjectExtensions.DeepEquals(left, other)).IsFalse();
    }

    [TestCase]
    public static void DeepEqualsTerminatesWhenAPropertyBuildsANewInstance()
    {
        AssertThat(GodotObjectExtensions.DeepEquals(new Turn(1), new Turn(1))).IsTrue();
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { new Turn(1), new Turn(1) }, new[] { new Turn(1), new Turn(1) })).IsTrue();
        // Flipped is read before Value and leads back to the pair it started from
        AssertThat(GodotObjectExtensions.DeepEquals(new Turn(1), new Turn(2))).IsFalse();
        AssertThat(GodotObjectExtensions.DeepEquals(new[] { new Turn(1), new Turn(1) }, new[] { new Turn(1), new Turn(2) })).IsFalse();
    }

    private sealed record Pair(int Number, string Text);

    private readonly struct Turn(int value)
    {
        public Turn Flipped => new(-Value);

        public int Value { get; } = value;
    }

    private sealed class Link(int value)
    {
        public int Value { get; } = value;

        public Link? Next { get; set; }
    }
}

public partial class Item : RefCounted
{
    public Item(string name, int count)
    {
        Name = name;
        Count = count;
    }

    public int Count { get; set; }
    public string Name { get; set; }
}

public partial class Player : Node
{
    private readonly Array<Item> items;
    private int myField;


    public Player(string name, int level, float health, bool isAlive, Array<Item> items)
    {
        this.items = items;
        Name = name;
        Level = level;
        Health = health;
        IsAlive = isAlive;
        myField = 42;
    }

    public int Level { get; set; }

    public float Health { get; set; }

    public bool IsAlive { get; set; }
}

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// A (<see cref="System.Boolean" />,<see cref="System.String"/>) pair
/// which is implicitly convertible to either of the boolean or the string.
/// </summary>
public readonly struct BoolString : IEquatable<BoolString>
{
    /// <summary>The boolean value held by this instance.</summary>
    public bool AsAsBool { get; }

    /// <summary>The string value held by this instance.</summary>
    public string AsString { get; }

    /// <summary>
    /// Create a <see cref="BoolString" />
    /// </summary>
    public BoolString(bool asBool, string asString)
    {
        AsAsBool = asBool;
        AsString = asString;
    }

    /// <summary>True if both value and <see cref="BoolString.ToString" /> match.</summary>
    public bool Equals(BoolString other) => AsAsBool == other.AsAsBool && AsString == other.AsString;

    /// <inheritdoc />
    public override int GetHashCode() => AsAsBool.GetHashCode() * 397 ^ (AsString != null ? AsString.GetHashCode() : 0);

    /// <inheritdoc />
    public override string ToString() => AsString;

    /// <summary>Return the inner <see cref="System.Boolean" /> value of <paramref name="value" /></summary>
    public static implicit operator bool(BoolString value) => value.AsAsBool;

    /// <summary>Create a new <see cref="BoolString" /> equal to <paramref name="value" />, with a blank message</summary>
    public static implicit operator BoolString(bool value) => new BoolString(value, "");

    /// <summary>Equality operator.</summary>
    public static bool operator ==(BoolString left, BoolString right) => left.Equals(right);

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(BoolString left, BoolString right) => !(left == right);

    /// <summary>Equality with <see cref="System.Boolean" />.</summary>
    public static bool operator ==(BoolString left, bool right) => left.Equals(right);

    /// <summary>Inequality with <see cref="System.Boolean" />.</summary>
    public static bool operator !=(BoolString left, bool right) => !(left == right);

    /// <summary>Equality with <see cref="System.Boolean" />.</summary>
    public static bool operator ==(bool left, BoolString right) => left == right.AsAsBool;

    /// <summary>Inequality with <see cref="System.Boolean" />.</summary>
    public static bool operator !=(bool left, BoolString right) => left != right.AsAsBool;

    /// <summary>Equality with <see cref="System.Boolean" />.</summary>
    public bool Equals(bool obj) => AsAsBool.Equals(obj);

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (obj is bool flag) return flag == AsAsBool;
        return !(obj.GetType() != GetType()) && Equals((BoolString)obj);
    }
}

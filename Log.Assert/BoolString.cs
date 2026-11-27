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
    public bool AsBool { get; }

    /// <summary>The string value held by this instance.</summary>
    public string AsString { get; }

    /// <summary>
    /// Create a <see cref="BoolString" />
    /// </summary>
    public BoolString(bool asBool, string asString)
    {
        AsBool = asBool;
        AsString = asString;
    }

    /// <summary>True if both value and <see cref="BoolString.ToString" /> match.</summary>
    public bool Equals(BoolString other) => AsBool == other.AsBool && AsString == other.AsString;

    /// <inheritdoc />
    public override int GetHashCode() => AsBool.GetHashCode() * 397 ^ (AsString != null ? AsString.GetHashCode() : 0);

    /// <inheritdoc />
    public override string ToString() => AsString;

    /// <summary>Return the inner <see cref="System.Boolean" /> value of <paramref name="value" /></summary>
    public static implicit operator bool(BoolString value) => value.AsBool;

    /// <summary>Return the inner <see cref="System.String" /> value of <paramref name="value" /></summary>
    public static implicit operator string(BoolString value) => value.AsString;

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
    public static bool operator ==(bool left, BoolString right) => left == right.AsBool;

    /// <summary>Inequality with <see cref="System.Boolean" />.</summary>
    public static bool operator !=(bool left, BoolString right) => left != right.AsBool;

    /// <summary>Equality with <see cref="System.Boolean" />.</summary>
    public bool Equals(bool obj) => AsBool.Equals(obj);

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (obj is bool flag) return flag == AsBool;
        return !(obj.GetType() != GetType()) && Equals((BoolString)obj);
    }
}

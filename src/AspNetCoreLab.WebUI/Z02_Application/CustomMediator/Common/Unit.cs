namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Common;

public struct Unit : IEquatable<Unit>
{
    public static readonly Unit Value = default;

    public override bool Equals(object? obj) => obj is Unit;
    public bool Equals(Unit other) => true; // All Unit instances are equal
    public override int GetHashCode() => 0; // All Unit instances have the same hash code
    public override string ToString() => "()"; // Represents a void tuple

    public static bool operator ==(Unit left, Unit right) => true;
    public static bool operator !=(Unit left, Unit right) => false;
}

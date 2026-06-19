namespace Roony.Error.Core;

/// <summary>
/// Representa una categoría de error del dominio.
/// </summary>
public class ErrorCategory
{
    public string Name { get; }
    public string Description { get; }

    public ErrorCategory(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public override bool Equals(object? obj)
    {
        if (obj is ErrorCategory other)
            return Name == other.Name;
            
        return false;
    }

    public override int GetHashCode() => Name.GetHashCode();
    
    public override string ToString() => Name;
}
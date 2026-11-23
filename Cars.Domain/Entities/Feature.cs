
namespace Cars.Domain.Entities;

public class Feature
{
    public Guid Id { get; private set; }
    
    public string Name { get; private set; } = string.Empty;
    
    private readonly List<Car> _cars = new();
    public IReadOnlyCollection<Car> Cars => _cars.AsReadOnly();
    
    public Feature(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
    
    private Feature() { } // For EF Core

}
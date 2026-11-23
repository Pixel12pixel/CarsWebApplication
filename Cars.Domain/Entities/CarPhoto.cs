
namespace Cars.Domain.Entities;

public class CarPhoto
{
    public Guid Id { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public bool IsMain { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    public Guid CarId { get; private set; }
    public Car Car { get; private set; } = null!;
    
    
    public CarPhoto(Guid id, string fileName, string url, bool isMain, Guid carId, Car car)
    {
        Id = id;
        FileName = fileName;
        Url = url;
        IsMain = isMain;
        CarId = carId;
        Car = car;
    }
    
    private CarPhoto() { } // For EF Core
}
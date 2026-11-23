using Cars.Domain.Entities;
using Cars.Shared.Common;

namespace Cars.Application.Abstractions;

public interface IPhotoRepository
{
    public Task<Result> SavePhotoAsync(CarPhoto photo, CancellationToken cancellationToken = default);
    
    public Task<Result<CarPhoto>> GetPhotoByIdAsync(Guid photoId, CancellationToken cancellationToken = default);
    
    public Task<Result> DeletePhotoAsync(CarPhoto photo, CancellationToken cancellationToken = default);
}
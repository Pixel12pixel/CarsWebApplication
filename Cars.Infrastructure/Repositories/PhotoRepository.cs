using Cars.Application.Abstractions;
using Cars.Domain.Entities;
using Cars.Shared.Common;

namespace Cars.Infrastructure.Repositories;

public class PhotoRepository : IPhotoRepository
{
    private readonly DataContext _context;

    
    public PhotoRepository(DataContext context)
    {
        _context = context;
    }


    public async Task<Result> SavePhotoAsync(CarPhoto photo, CancellationToken cancellationToken = default)
    {
        _context.CarPhotos.Add(photo);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<CarPhoto>> GetPhotoByIdAsync(Guid photoId, CancellationToken cancellationToken = default)
    {
        var photo = await _context.CarPhotos.FindAsync(new object[] { photoId }, cancellationToken);
        if (photo == null)
        {
            return Result<CarPhoto>.Failure("Photo not found.");
        }

        return Result<CarPhoto>.Success(photo);
    }

    public async Task<Result> DeletePhotoAsync(CarPhoto photo, CancellationToken cancellationToken = default)
    {
        _context.CarPhotos.Remove(photo);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
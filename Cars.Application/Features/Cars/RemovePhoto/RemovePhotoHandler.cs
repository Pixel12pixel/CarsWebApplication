
using Cars.Application.Abstractions;
using Cars.Contracts.Cars;
using Cars.Shared.Common;
using MediatR;

namespace Cars.Application.Features.Cars.RemovePhoto;

public class RemovePhotoHandler : IRequestHandler<RemovePhotoCommand, Result<RemovePhotoResponse>>
{
    private readonly IPhotoRepository _photoRepository;
    
    public RemovePhotoHandler(IPhotoRepository photoRepository)
    {
        _photoRepository = photoRepository;
    }
    
    public async Task<Result<RemovePhotoResponse>> Handle(RemovePhotoCommand request, CancellationToken cancellationToken)
    {
        var photoResult = await _photoRepository.GetPhotoByIdAsync(request.photoId, cancellationToken);
        
        if (!photoResult.IsSuccess)
        {
            return Result<RemovePhotoResponse>.Failure($"Photo with ID {request.photoId} not found.");
        }
        
        var photo = photoResult.Value;

        var result = await _photoRepository.DeletePhotoAsync(photo, cancellationToken);
        if (!result.IsSuccess)
        {
            return Result<RemovePhotoResponse>.Failure("Failed to delete photo.");
        }

        return Result<RemovePhotoResponse>.Success(new RemovePhotoResponse(photo.FileName));
    }
}
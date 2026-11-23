
using Cars.Application.Abstractions;
using Cars.Contracts.Cars;
using Cars.Domain.Entities;
using Cars.Shared.Common;
using MediatR;

namespace Cars.Application.Features.Cars.UploadPhoto;

public class UploadPhotoHandler : IRequestHandler<UploadPhotoCommand, Result<UploadPhotoResponse>>
{
    private readonly IPhotoRepository _photoService;
    private readonly ICarsRepository _carsRepository;
    
    public UploadPhotoHandler(IPhotoRepository photoService, ICarsRepository carsRepository)
    {
        _photoService = photoService;
        _carsRepository = carsRepository;
    }
    
    public async Task<Result<UploadPhotoResponse>> Handle(UploadPhotoCommand request, CancellationToken cancellationToken)
    {
        var car = await _carsRepository.GetCarByIdAsync(request.CarId, cancellationToken);
        if (car == null)
        {
            return Result<UploadPhotoResponse>.Failure("Car not found");
        }
        
        var isMainPhoto = car.Photos.Count == 0;
        
        var photo = new CarPhoto(Guid.NewGuid(), request.FileName, request.Url, isMainPhoto, car.Id, car);
        
        var result = await _photoService.SavePhotoAsync(photo, cancellationToken);
        
        if (result.IsSuccess)
        {
            return Result<UploadPhotoResponse>.Success(new UploadPhotoResponse(request.Url));
        }
        else
        {
            return Result<UploadPhotoResponse>.Failure(result.Error);
        }
    }
}
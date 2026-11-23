
using Cars.Application.Abstractions;
using Cars.Application.Abstractions.Messaging;
using Cars.Contracts.Cars;
using Cars.Shared.Common;

namespace Cars.Application.Features.Cars.UpdateFeatures;

public class UpdateFeaturesHandler : MediatR.IRequestHandler<UpdateFeaturesCommand, Result<UpdateFeaturesResponse>>
{
    private readonly ICarsRepository _carsRepository;
    
    private readonly IFeatureRepository _featureRepository;
    
    public UpdateFeaturesHandler(ICarsRepository carsRepository, IFeatureRepository featureRepository)
    {
        _carsRepository = carsRepository;
        _featureRepository = featureRepository;
    }
    
    public async Task<Result<UpdateFeaturesResponse>> Handle(UpdateFeaturesCommand request, CancellationToken cancellationToken)
    {
        var car = await _carsRepository.GetCarByIdAsync(request.CarId, cancellationToken);
        if (car == null)
        {
            return Result<UpdateFeaturesResponse>.Failure("Car not found");
        }
        
        var features = await _featureRepository.GetAllFeaturesAsync(cancellationToken);
        if (features == null)
        {
            return Result<UpdateFeaturesResponse>.Failure("Features not found");
        }

        if (request.Features == null)
        {
            return Result<UpdateFeaturesResponse>.Failure("Feature IDs not provided");
        }

        if (request.Features.Count == 0)
        {
            return Result<UpdateFeaturesResponse>.Failure("No feature IDs provided");
        }

        var selectedFeatures = features.Where(f => request.Features.Contains(f.Id)).ToList();
        
        car.UpdateFeatures(selectedFeatures);
        
        var updatedCar = await _carsRepository.UpdateCarAsync(car, cancellationToken);
        if (updatedCar == null)
        {
            return Result<UpdateFeaturesResponse>.Failure("Failed to update car");
        }
        return Result<UpdateFeaturesResponse>.Success(new UpdateFeaturesResponse());
    }
}
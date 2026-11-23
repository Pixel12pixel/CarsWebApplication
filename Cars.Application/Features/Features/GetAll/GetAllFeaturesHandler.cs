using Cars.Application.Abstractions.Messaging;
using Cars.Contracts.Common;
using Cars.Contracts.Features;
using Cars.Shared.Common;

namespace Cars.Application.Features.Features.GetAll;

public class GetAllFeaturesHandler : MediatR.IRequestHandler<GetAllFeaturesQuery, Result<GetAllFeaturesResponse>>
{
    private readonly IFeatureRepository _featureRepository;
    
    public GetAllFeaturesHandler(IFeatureRepository featureRepository)
    {
        _featureRepository = featureRepository;
    }
    
    public async Task<Result<GetAllFeaturesResponse>> Handle(GetAllFeaturesQuery request, CancellationToken cancellationToken)
    {
        var features = await _featureRepository.GetAllFeaturesAsync(cancellationToken);
        var featureDtos = features.Select(feature => new FeatureDto(feature.Id, feature.Name)).ToArray();

        return Result<GetAllFeaturesResponse>.Success(new GetAllFeaturesResponse(featureDtos));
    }
}
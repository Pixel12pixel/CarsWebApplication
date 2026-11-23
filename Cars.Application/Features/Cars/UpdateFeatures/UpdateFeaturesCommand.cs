
using Cars.Contracts.Cars;
using Cars.Shared.Common;
using MediatR;

namespace Cars.Application.Features.Cars.UpdateFeatures;

public record UpdateFeaturesCommand(Guid CarId, List<Guid> Features) : IRequest<Result<UpdateFeaturesResponse>>;
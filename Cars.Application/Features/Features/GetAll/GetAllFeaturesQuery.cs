

using Cars.Contracts.Features;
using Cars.Shared.Common;
using MediatR;

namespace Cars.Application.Features.Features.GetAll;

public record GetAllFeaturesQuery() : IRequest<Result<GetAllFeaturesResponse>>;
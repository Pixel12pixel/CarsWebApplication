
using Cars.Contracts.Cars;
using Cars.Shared.Common;
using MediatR;

namespace Cars.Application.Features.Cars.RemovePhoto;

public record RemovePhotoCommand(Guid carId, Guid photoId) : IRequest<Result<RemovePhotoResponse>>;
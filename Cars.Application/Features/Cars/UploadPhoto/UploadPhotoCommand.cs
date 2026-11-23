
using Cars.Contracts.Cars;
using Cars.Shared.Common;
using MediatR;

namespace Cars.Application.Features.Cars.UploadPhoto;

public record UploadPhotoCommand(Guid CarId, string FileName, string Url) : IRequest<Result<UploadPhotoResponse>>;

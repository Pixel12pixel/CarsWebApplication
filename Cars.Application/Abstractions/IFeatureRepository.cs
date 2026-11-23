
using Cars.Domain.Entities;

namespace Cars.Application.Abstractions.Messaging;

public interface IFeatureRepository
{
    Task<List<Feature>> GetAllFeaturesAsync(CancellationToken cancellationToken = default);
}
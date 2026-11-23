
using Cars.Application.Abstractions.Messaging;
using Cars.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cars.Infrastructure.Repositories;

public class FeatureRepository : IFeatureRepository
{
    private readonly DataContext _context;
    
    public FeatureRepository(DataContext context)
    {
        _context = context;
    }
    
    public async Task<List<Feature>> GetAllFeaturesAsync(CancellationToken cancellationToken)
    {
        var features = await _context.Features.ToListAsync(cancellationToken);
        return features;
    }
}
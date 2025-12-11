using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Handlers;

public class GetLicensesQueryHandler : IRequestHandler<CQRS.Queries.GetLicensesQuery, List<License>>
{
    private readonly ApplicationDbContext _db;
    public GetLicensesQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<List<License>> Handle(CQRS.Queries.GetLicensesQuery request, CancellationToken cancellationToken)
    {
        return await _db.Licenses.Where(l => l.TenantId == request.TenantId).ToListAsync(cancellationToken);
    }
}

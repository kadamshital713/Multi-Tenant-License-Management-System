using MediatR;

namespace CQRS.Handlers;

public class CreateLicenseCommandHandler : IRequestHandler<CQRS.Commands.CreateLicenseCommand, Guid>
{
    private readonly ApplicationDbContext _db;
    public CreateLicenseCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<Guid> Handle(CQRS.Commands.CreateLicenseCommand request, CancellationToken cancellationToken)
    {
        var entity = new License
        {
            Id = Guid.NewGuid(),
            TenantId = request.TenantId,
            HolderName = request.HolderName,
            Type = request.Type,
            IssueDate = DateTime.UtcNow,
            ExpiryDate = request.ExpiryDate
        };
        _db.Licenses.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

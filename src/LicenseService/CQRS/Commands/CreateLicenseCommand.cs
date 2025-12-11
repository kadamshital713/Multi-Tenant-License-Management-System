using MediatR;

namespace CQRS.Commands;

public record CreateLicenseCommand(string TenantId, string HolderName, string Type, DateTime ExpiryDate) : IRequest<Guid>;

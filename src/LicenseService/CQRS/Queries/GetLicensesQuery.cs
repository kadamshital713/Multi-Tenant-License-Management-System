using MediatR;
using System.Collections.Generic;

namespace CQRS.Queries;

public record GetLicensesQuery(string TenantId) : IRequest<List<License>>;

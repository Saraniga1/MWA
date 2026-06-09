using Application.Abstractions.Repositories.TestModule;

using Domain.Entities.TestModule;

using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories.TestModule;

internal class TestRepository(IAppDbContext context, ILocalizationService localizer)
    : Repository<Test>(context, localizer), ITestRepository
{
}

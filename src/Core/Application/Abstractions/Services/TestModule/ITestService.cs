using Application.Models.Dtos.TestModule.TestContracts;

namespace Application.Abstractions.Services.TestModule;

public interface ITestService
{
    Task<Result<TestDto>> CreateAsync(
        CreateTestDto request,
        CancellationToken cancellationToken = default);

    Task<Result<TestDto>> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result<List<TestDto>>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Result<TestDto>> UpdateAsync(
        Guid id,
        UpdateTestDto request,
        CancellationToken cancellationToken = default);

    Task<Result<SuccessDto>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}

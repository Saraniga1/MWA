using Application.Abstractions.Repositories.TestModule;
using Application.Abstractions.Services.TestModule;
using Application.Models.Dtos.TestModule.TestContracts;

using Domain.Entities.TestModule;

namespace Application.Services.TestModule;

internal class TestService(
    ITestRepository _testRepository,
    IUnitOfWork _unitOfWork,
    ILocalizationService _localizer) : ITestService
{
    public async Task<Result<TestDto>> CreateAsync(CreateTestDto request, CancellationToken cancellationToken = default)
    {
        var test = Test.Create(request.Message);

        var data = await _testRepository.AddAsync(test, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TestDto>.Success(TestDto.FromEntity(data));
    }

    public async Task<Result<TestDto>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var data = await _testRepository.GetAsync(id, cancellationToken);

        if (data == null)
            return Result<TestDto>.Failure(ErrorCodes.NotFound, _localizer.Get(CommonErrorLocalizationKeys.ResourceNotFound));

        return Result<TestDto>.Success(TestDto.FromEntity(data));
    }

    public async Task<Result<List<TestDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tests = await _testRepository.GetAllAsync(null, cancellationToken);

        return Result<List<TestDto>>
            .Success(tests.Select(TestDto.FromEntity).ToList());
    }

    public async Task<Result<TestDto>> UpdateAsync(Guid id, UpdateTestDto request, CancellationToken cancellationToken = default)
    {
        var existingTest = await _testRepository.GetAsync(id, cancellationToken);

        if (existingTest == null)
            return Result<TestDto>.Failure(ErrorCodes.NotFound, _localizer.Get(CommonErrorLocalizationKeys.ResourceNotFound));

        existingTest.Update(request.Message);

        var updated = await _testRepository.UpdateAsync(existingTest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<TestDto>.Success(TestDto.FromEntity(updated));
    }

    public async Task<Result<SuccessDto>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existingTest = await _testRepository.GetAsync(id, cancellationToken);

        if (existingTest == null)
            return Result<SuccessDto>.Failure(ErrorCodes.NotFound, _localizer.Get(CommonErrorLocalizationKeys.ResourceNotFound));

        await _testRepository.DeleteAsync(existingTest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<SuccessDto>.Success(SuccessDto.Delete(_localizer));
    }
}

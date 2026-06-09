using Api.Models.RequestModels.TestModule.TestContracts;

using Application.Abstractions.Services.TestModule;

namespace Api.Controllers.TestModule;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class TestController(ITestService _testService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await _testService.GetAllAsync(cancellationToken)
            .ConfigureAwait(false);
        return result.ToActionResult();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _testService.GetAsync(id, cancellationToken)
            .ConfigureAwait(false);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateTestRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _testService.CreateAsync(request.Test, cancellationToken)
            .ConfigureAwait(false);
        return result.ToActionResult();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UpdateTestRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _testService.UpdateAsync(id, request.Test, cancellationToken)
            .ConfigureAwait(false);
        return result.ToActionResult();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _testService.DeleteAsync(id, cancellationToken)
            .ConfigureAwait(false);
        return result.ToActionResult();
    }
}

using Domain.Entities.TestModule;

namespace Application.Models.Dtos.TestModule.TestContracts;

public partial record TestDto
{
    public static TestDto FromEntity(Test entity)
    {
        return new TestDto(entity.Id, entity.Message);
    }
}

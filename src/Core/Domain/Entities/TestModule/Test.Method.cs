namespace Domain.Entities.TestModule;

public partial class Test
{
    private Test() { }

    public static Test Create(string message)
    {
        var test = new Test
        {
            Id = Guid.NewGuid(),
            Message = message
        };

        test.Validate();
        return test;
    }

    public void Update(string message)
    {
        Message = message;
        Validate();
    }
}

namespace Domain.Entities.TestModule;

public partial class Test
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Message))
            throw new ArgumentNullException(nameof(Message));
    }
}

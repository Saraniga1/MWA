using Domain.Entities.TestModule;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityConfigurations.TestModule;

public class TestConfiguration : BaseEntityConfiguration<Test>
{
    public override void Configure(EntityTypeBuilder<Test> builder)
    {
        base.Configure(builder);

        builder.ToTable("Tests", DatabaseSchemas.TestModule);

        builder.Property(p => p.Message)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(p => p.Message);
    }
}

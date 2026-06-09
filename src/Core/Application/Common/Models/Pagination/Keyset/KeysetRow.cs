namespace Application.Common.Models.Pagination.Keyset;

public class KeysetRow<TDto, TKey>
{
    public TKey Key { get; set; } = default!;
    public Guid Id { get; set; }
    public TDto Dto { get; set; } = default!;
}

namespace TMS.Domain.Common;

public abstract class GenericEntity<TKey>
{
    public TKey Id { get; init; } = default!;
}

public abstract class BaseEntity: GenericEntity<Guid>
{
}

public abstract class BaseIntEntity: GenericEntity<int>
{
}

public abstract class BaseBigIntEntity : GenericEntity<long>
{
}

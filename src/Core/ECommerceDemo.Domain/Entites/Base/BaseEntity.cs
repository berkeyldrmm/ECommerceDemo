using ECommerceDemo.Domain.Entites.Base.Abtract;

namespace ECommerceDemo.Domain.Entites.Base;

public class BaseEntity : IBaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

namespace CleanArchitecture.Domain.Common.Entities;
public abstract class BaseAuditedEntity<TKey> : BaseEntity<TKey>, IHasCreationTime, IHasModificationTime, IHasDeletionTime,
  ICreationAudited, IModificationAudited, IDeletionAudited, ISoftDelete
{
    public DateTime? DeletedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
    public int? LastModifiedUserId { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? CreatedUserId { get; set; }
    public int? DeletedUserId { get; set; }
    public bool IsDeleted { get; set; }
}
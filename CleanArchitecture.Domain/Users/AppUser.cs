using CleanArchitecture.Domain.Common.Entities;

namespace CleanArchitecture.Domain.Users;

public class AppUser : BaseEntity<Guid>
{
    public required string Email { get; set; }
}

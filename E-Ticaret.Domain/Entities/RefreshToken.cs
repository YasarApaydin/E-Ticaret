using E_Ticaret.Domain.Common;

namespace E_Ticaret.Domain.Entities;
public class RefreshToken:BaseEntity
{

    public Guid UserId { get; set; }
    public AppUser User { get; set; } = default!;

    public string TokenHash { get; set; } = default!;
    public DateTimeOffset Expires { get; set; }
    public bool IsRevoked { get; set; } = false;

    public string? ReplacedByTokenHash { get; set; }
}

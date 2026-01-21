

namespace ContactManagement.Infrastructure.Data;

public partial class Contact
{
    public int ContactId { get; set; }

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string Phone { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Aadhaar { get; set; } = null!;

    public string Company { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}

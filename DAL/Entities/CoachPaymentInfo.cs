using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class CoachPaymentInfo
{
    public int CoachId { get; set; }

    public string? QrcodeUrl { get; set; }

    public string? BankName { get; set; }

    public string? AccountNumber { get; set; }

    public string? AccountHolder { get; set; }

    public virtual CoachProfile Coach { get; set; } = null!;
}

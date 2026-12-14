using System;
using System.Collections.Generic;

namespace SendmailAPI.Models;

public partial class Email
{
    public Guid Id { get; set; }

    public string To { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public DateTime? RegTime { get; set; }
}

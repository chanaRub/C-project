using System;
using System.Collections.Generic;

namespace Dal.Do;

public partial class Meeting
{
    public int Id { get; set; }

    public int BridesId { get; set; }

    public int PractyId { get; set; }

    public DateTime Time { get; set; }

    public virtual Bride Brides { get; set; } = null!;

    public virtual Practy Practy { get; set; } = null!;
}

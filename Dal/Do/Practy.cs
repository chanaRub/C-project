using System;
using System.Collections.Generic;

namespace Dal.Do;

public partial class Practy
{
    public int Id { get; set; }

    public string ClassName { get; set; } = null!;

    public int? ServiceWoman { get; set; }

    public string ClassCall { get; set; } = null!;

    public virtual ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
}

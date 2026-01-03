using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Financialyear
{
    public Guid Financialyearid { get; set; }

    public string? financialyear { get; set; }

    public bool Deleted { get; set; }

    public virtual ICollection<Goalsetting> Goalsettings { get; set; } = new List<Goalsetting>();
}

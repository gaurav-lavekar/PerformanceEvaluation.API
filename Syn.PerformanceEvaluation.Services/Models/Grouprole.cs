using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Grouprole
{
    public Guid Grouproleid { get; set; }

    public Guid Groupid { get; set; }

    public Guid Roleid { get; set; }

    public BitArray Deleted { get; set; } = null!;
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Groupuser
{
    public Guid Groupuserid { get; set; }

    public Guid Groupid { get; set; }

    public Guid Userid { get; set; }

    public BitArray Deleted { get; set; } = null!;
}

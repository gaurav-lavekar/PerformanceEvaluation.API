using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Role
{
    public Guid Roleid { get; set; }

    public string Rolename { get; set; } = null!;

    public BitArray Deleted { get; set; } = null!;
}

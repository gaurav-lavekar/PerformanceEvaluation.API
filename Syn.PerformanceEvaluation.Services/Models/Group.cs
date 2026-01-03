using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Group
{
    public Guid Groupid { get; set; }

    public string Groupname { get; set; } = null!;

    public Guid? Roleid { get; set; }

    public BitArray Deleted { get; set; } = null!;

    public BitArray? Isdefault { get; set; }
}

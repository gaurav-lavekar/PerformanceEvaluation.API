using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Permission
{
    public Guid Permissionid { get; set; }

    public string Permissionname { get; set; } = null!;

    public BitArray Deleted { get; set; } = null!;
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Moduleobject
{
    public Guid Objid { get; set; }

    public string Objname { get; set; } = null!;

    public string Uitag { get; set; } = null!;

    public BitArray Deleted { get; set; } = null!;

    public string? Entityquery { get; set; }
}

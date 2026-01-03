using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Rolemapping
{
    public Guid Rolemapid { get; set; }

    public Guid Roleid { get; set; }

    public Guid Objid { get; set; }

    public Guid Permissionid { get; set; }

    public DateTime? Createdon { get; set; }

    public int? Orderno { get; set; }

    public BitArray Deleted { get; set; } = null!;

    public virtual ICollection<Roleentitymapping> Roleentitymappings { get; set; } = new List<Roleentitymapping>();
}

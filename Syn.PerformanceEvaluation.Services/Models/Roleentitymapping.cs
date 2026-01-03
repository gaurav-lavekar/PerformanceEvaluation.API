using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Roleentitymapping
{
    public Guid Roleentitymappingid { get; set; }

    public Guid? Rolemapid { get; set; }

    public Guid? Entityid { get; set; }

    public bool Deleted { get; set; }

    public virtual Rolemapping? Rolemap { get; set; }
}

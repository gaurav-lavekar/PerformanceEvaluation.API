using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Goalperspective
{
    public Guid Goalperspectiveid { get; set; }

    public string? Goalperspectivename { get; set; }

    public bool Deleted { get; set; }

    public virtual ICollection<Goaldetail> Goaldetails { get; set; } = new List<Goaldetail>();
}

using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Goaldetail
{
    public Guid Goaldetailsid { get; set; }

    public Guid? Goalsettingid { get; set; }

    public Guid? Goalperspectiveid { get; set; }

    public string? Goaldescription { get; set; }

    public DateTime? Goalstartdate { get; set; }

    public DateTime? Goalenddate { get; set; }

    public string? Goalmeasurementunit { get; set; }

    public string? Goaltargetvalue { get; set; }

    public bool Deleted { get; set; }

    public string? Goalstatus { get; set; }

    public string? Createdby { get; set; }

    public virtual Goalperspective? Goalperspective { get; set; }

    public virtual Goalsetting? Goalsetting { get; set; }
}

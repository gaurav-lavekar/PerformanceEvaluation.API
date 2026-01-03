using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Goalsetting
{
    public Guid Goalsettingid { get; set; }

    public Guid? Employeeid { get; set; }

    public bool Deleted { get; set; }

    public Guid? Financialyearid { get; set; }

    public virtual ICollection<Assessmentdetail> Assessmentdetails { get; set; } = new List<Assessmentdetail>();

    public virtual Employee? Employee { get; set; }

    public virtual Financialyear? Financialyear { get; set; }

    public virtual ICollection<Goaldetail> Goaldetails { get; set; } = new List<Goaldetail>();
}

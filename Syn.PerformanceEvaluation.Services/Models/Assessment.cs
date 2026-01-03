using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Assessment
{
    public Guid Assessmentid { get; set; }

    public string? Assessmentperiod { get; set; }

    public string? Assessmentyear { get; set; }

    public string? Assessmentquarter { get; set; }

    public string? Assessmentstatus { get; set; }

    public Guid Employeeid { get; set; }

    public bool Deleted { get; set; }

    public int? Overallrating { get; set; }

    public virtual ICollection<Assessmentdetail> Assessmentdetails { get; set; } = new List<Assessmentdetail>();

    public virtual ICollection<Assessmentqualitative> Assessmentqualitatives { get; set; } = new List<Assessmentqualitative>();

    public virtual Employee Employee { get; set; } = null!;
}

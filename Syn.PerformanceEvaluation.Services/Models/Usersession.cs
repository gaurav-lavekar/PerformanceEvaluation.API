using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Usersession
{
    public Guid Usersessionid { get; set; }

    public string Username { get; set; } = null!;

    public string? Workstation { get; set; }

    public string? Useragent { get; set; }

    public string? Application { get; set; }

    public string? Culture { get; set; }

    public DateTime? Logintime { get; set; }

    public DateTime? Logouttime { get; set; }

    public Guid? Sessionid { get; set; }

    public bool? Deleted { get; set; }
}

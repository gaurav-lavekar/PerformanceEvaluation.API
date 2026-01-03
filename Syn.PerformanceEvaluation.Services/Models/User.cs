using System;
using System.Collections;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class User
{
    public Guid Userid { get; set; }

    public string Username { get; set; } = null!;

    public string? Password { get; set; }

    public string Userfirstname { get; set; } = null!;

    public string Userlastname { get; set; } = null!;

    public string Useremailid { get; set; } = null!;

    public string? Usermobilenumber { get; set; }

    public BitArray Active { get; set; } = null!;

    public BitArray Deleted { get; set; } = null!;

    public BitArray Isldapuser { get; set; } = null!;

    public virtual Employee UsernameNavigation { get; set; } = null!;
}

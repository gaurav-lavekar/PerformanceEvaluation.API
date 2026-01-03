using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Syn.PerformanceEvaluation.Entities;

namespace Syn.PerformanceEvaluation.Services;

public partial class SynperfappraisalContext : DbContext
{
    public SynperfappraisalContext()
    {
    }

    public SynperfappraisalContext(DbContextOptions<SynperfappraisalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Assessment> Assessments { get; set; }

    public virtual DbSet<Assessmentdetail> Assessmentdetails { get; set; }

    public virtual DbSet<Assessmentqualitative> Assessmentqualitatives { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Financialyear> Financialyears { get; set; }

    public virtual DbSet<Goaldetail> Goaldetails { get; set; }

    public virtual DbSet<Goalperspective> Goalperspectives { get; set; }

    public virtual DbSet<Goalsetting> Goalsettings { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Grouprole> Grouproles { get; set; }

    public virtual DbSet<Groupuser> Groupusers { get; set; }

    public virtual DbSet<Moduleobject> Moduleobjects { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<Ratingcategory> Ratingcategories { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Roleentitymapping> Roleentitymappings { get; set; }

    public virtual DbSet<Rolemapping> Rolemappings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Usersession> Usersessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.HasKey(e => e.Assessmentid).HasName("assessmentmaster_pkey");

            entity.ToTable("assessments");

            entity.Property(e => e.Assessmentid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("assessmentid");
            entity.Property(e => e.Assessmentperiod).HasColumnName("assessmentperiod");
            entity.Property(e => e.Assessmentquarter).HasColumnName("assessmentquarter");
            entity.Property(e => e.Assessmentstatus).HasColumnName("assessmentstatus");
            entity.Property(e => e.Assessmentyear)
                .HasDefaultValueSql("'FY 2024-25'::character varying")
                .HasColumnType("character varying")
                .HasColumnName("assessmentyear");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Employeeid).HasColumnName("employeeid");
            entity.Property(e => e.Overallrating).HasColumnName("overallrating");

            entity.HasOne(d => d.Employee).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.Employeeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("assessmentmaster_employeeid_fkey");
        });

        modelBuilder.Entity<Assessmentdetail>(entity =>
        {
            entity.HasKey(e => e.Assessmentdetailsid).HasName("assessmentdetailmaster_pkey");

            entity.ToTable("assessmentdetails");

            entity.Property(e => e.Assessmentdetailsid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("assessmentdetailsid");
            entity.Property(e => e.Actual).HasColumnName("actual");
            entity.Property(e => e.Appraiseecomments).HasColumnName("appraiseecomments");
            entity.Property(e => e.Appraisercomments).HasColumnName("appraisercomments");
            entity.Property(e => e.Appraiserrating).HasColumnName("appraiserrating");
            entity.Property(e => e.Assessmentid).HasColumnName("assessmentid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Goalsettingid).HasColumnName("goalsettingid");
            entity.Property(e => e.Selfrating).HasColumnName("selfrating");

            entity.HasOne(d => d.Assessment).WithMany(p => p.Assessmentdetails)
                .HasForeignKey(d => d.Assessmentid)
                .HasConstraintName("assessmentdetailmaster_assessmentid_fkey");

            entity.HasOne(d => d.Goalsetting).WithMany(p => p.Assessmentdetails)
                .HasForeignKey(d => d.Goalsettingid)
                .HasConstraintName("assessmentdetails_goalsettingid_fkey");
        });

        modelBuilder.Entity<Assessmentqualitative>(entity =>
        {
            entity.HasKey(e => e.Assessmentqualitativeid).HasName("assessmentqualitatives_pkey");

            entity.ToTable("assessmentqualitatives");

            entity.Property(e => e.Assessmentqualitativeid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("assessmentqualitativeid");
            entity.Property(e => e.Assessmentid).HasColumnName("assessmentid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Qualitativeitemcomment).HasColumnName("qualitativeitemcomment");
            entity.Property(e => e.Qualitativeitemid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("qualitativeitemid");
            entity.Property(e => e.Qualitativeitemname)
                .HasMaxLength(30)
                .HasColumnName("qualitativeitemname");
            entity.Property(e => e.Qualitativeitemscale).HasColumnName("qualitativeitemscale");

            entity.HasOne(d => d.Assessment).WithMany(p => p.Assessmentqualitatives)
                .HasForeignKey(d => d.Assessmentid)
                .HasConstraintName("assessmentqualitatives_assessmentid_fkey");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Employeeid).HasName("employeemaster_pkey");

            entity.ToTable("employee");

            entity.HasIndex(e => e.Employeeloginid, "employeemaster_employeeloginid_key").IsUnique();

            entity.Property(e => e.Employeeid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("employeeid");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Activefromdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("activefromdate");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Createdon)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdon");
            entity.Property(e => e.Dateofconfirmation)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("dateofconfirmation");
            entity.Property(e => e.Dateofjoining)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("dateofjoining");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Designation).HasColumnName("designation");
            entity.Property(e => e.Emailid).HasColumnName("emailid");
            entity.Property(e => e.Empid)
                .HasMaxLength(30)
                .HasColumnName("empid");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.Employeeloginid).HasColumnName("employeeloginid");
            entity.Property(e => e.Firstname).HasColumnName("firstname");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Highesteducationqualification).HasColumnName("highesteducationqualification");
            entity.Property(e => e.Inactivefromdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("inactivefromdate");
            entity.Property(e => e.Lastname).HasColumnName("lastname");
            entity.Property(e => e.Middlename).HasColumnName("middlename");
            entity.Property(e => e.Modifiedby).HasColumnName("modifiedby");
            entity.Property(e => e.Modifiedon)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modifiedon");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Supervisorid).HasColumnName("supervisorid");

            entity.HasOne(d => d.Supervisor).WithMany(p => p.InverseSupervisor)
                .HasForeignKey(d => d.Supervisorid)
                .HasConstraintName("employee_supervisorid_fkey");
        });

        modelBuilder.Entity<Financialyear>(entity =>
        {
            entity.HasKey(e => e.Financialyearid).HasName("financialyear_pkey");

            entity.ToTable("financialyear");

            entity.Property(e => e.Financialyearid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("financialyearid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.financialyear)
                .HasMaxLength(25)
                .HasDefaultValueSql("'FY 2024-25'::character varying")
                .HasColumnName("financialyear");
        });

        modelBuilder.Entity<Goaldetail>(entity =>
        {
            entity.HasKey(e => e.Goaldetailsid).HasName("goaldetailsmaster_pkey");

            entity.ToTable("goaldetails");

            entity.Property(e => e.Goaldetailsid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("goaldetailsid");
            entity.Property(e => e.Createdby)
                .HasMaxLength(50)
                .HasColumnName("createdby");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Goaldescription).HasColumnName("goaldescription");
            entity.Property(e => e.Goalenddate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("goalenddate");
            entity.Property(e => e.Goalmeasurementunit).HasColumnName("goalmeasurementunit");
            entity.Property(e => e.Goalperspectiveid).HasColumnName("goalperspectiveid");
            entity.Property(e => e.Goalsettingid).HasColumnName("goalsettingid");
            entity.Property(e => e.Goalstartdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("goalstartdate");
            entity.Property(e => e.Goalstatus)
                .HasMaxLength(30)
                .HasColumnName("goalstatus");
            entity.Property(e => e.Goaltargetvalue).HasColumnName("goaltargetvalue");

            entity.HasOne(d => d.Goalperspective).WithMany(p => p.Goaldetails)
                .HasForeignKey(d => d.Goalperspectiveid)
                .HasConstraintName("goaldetailsmaster_goalpersepectiveid_fkey");

            entity.HasOne(d => d.Goalsetting).WithMany(p => p.Goaldetails)
                .HasForeignKey(d => d.Goalsettingid)
                .HasConstraintName("goaldetailsmaster_goalsettingid_fkey");
        });

        modelBuilder.Entity<Goalperspective>(entity =>
        {
            entity.HasKey(e => e.Goalperspectiveid).HasName("goalperspectivemaster_pkey");

            entity.ToTable("goalperspectives");

            entity.Property(e => e.Goalperspectiveid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("goalperspectiveid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Goalperspectivename).HasColumnName("goalperspectivename");
        });

        modelBuilder.Entity<Goalsetting>(entity =>
        {
            entity.HasKey(e => e.Goalsettingid).HasName("goalsettingmaster_pkey");

            entity.ToTable("goalsetting");

            entity.Property(e => e.Goalsettingid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("goalsettingid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Employeeid).HasColumnName("employeeid");
            entity.Property(e => e.Financialyearid).HasColumnName("financialyearid");

            entity.HasOne(d => d.Employee).WithMany(p => p.Goalsettings)
                .HasForeignKey(d => d.Employeeid)
                .HasConstraintName("goalsettingmaster_employeeid_fkey");

            entity.HasOne(d => d.Financialyear).WithMany(p => p.Goalsettings)
                .HasForeignKey(d => d.Financialyearid)
                .HasConstraintName("fk_financialyearid");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Groupid).HasName("group_pk");

            entity.ToTable("Group");

            entity.Property(e => e.Groupid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("groupid");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Groupname)
                .HasMaxLength(100)
                .HasColumnName("groupname");
            entity.Property(e => e.Isdefault)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("isdefault");
            entity.Property(e => e.Roleid).HasColumnName("roleid");
        });

        modelBuilder.Entity<Grouprole>(entity =>
        {
            entity.HasKey(e => e.Grouproleid).HasName("userrole_pk");

            entity.ToTable("grouprole");

            entity.Property(e => e.Grouproleid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("grouproleid");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Groupid).HasColumnName("groupid");
            entity.Property(e => e.Roleid).HasColumnName("roleid");
        });

        modelBuilder.Entity<Groupuser>(entity =>
        {
            entity.HasKey(e => e.Groupuserid).HasName("usergroup_pk");

            entity.ToTable("groupuser");

            entity.Property(e => e.Groupuserid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("groupuserid");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Groupid).HasColumnName("groupid");
            entity.Property(e => e.Userid).HasColumnName("userid");
        });

        modelBuilder.Entity<Moduleobject>(entity =>
        {
            entity.HasKey(e => e.Objid).HasName("moduleobject_pk");

            entity.ToTable("moduleobject");

            entity.Property(e => e.Objid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("objid");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Entityquery)
                .HasMaxLength(500)
                .HasColumnName("entityquery");
            entity.Property(e => e.Objname)
                .HasMaxLength(150)
                .HasColumnName("objname");
            entity.Property(e => e.Uitag)
                .HasMaxLength(20)
                .HasColumnName("uitag");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Permissionid).HasName("permission_pk");

            entity.ToTable("Permission");

            entity.HasIndex(e => e.Permissionname, "permission_unique").IsUnique();

            entity.Property(e => e.Permissionid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("permissionid");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Permissionname)
                .HasMaxLength(20)
                .HasColumnName("permissionname");
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasKey(e => e.Ratingid).HasName("ratings_pkey");

            entity.ToTable("ratings");

            entity.Property(e => e.Ratingid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("ratingid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Ratingcategoryid).HasColumnName("ratingcategoryid");
            entity.Property(e => e.Ratingscale).HasColumnName("ratingscale");

            entity.HasOne(d => d.Ratingcategory).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.Ratingcategoryid)
                .HasConstraintName("ratings_ratingcategoryid_fkey");
        });

        modelBuilder.Entity<Ratingcategory>(entity =>
        {
            entity.HasKey(e => e.Ratingcategoryid).HasName("ratingcategory_pkey");

            entity.ToTable("ratingcategory");

            entity.Property(e => e.Ratingcategoryid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("ratingcategoryid");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Ratingcategoryname).HasColumnName("ratingcategoryname");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Roleid).HasName("role_pk");

            entity.ToTable("Role");

            entity.Property(e => e.Roleid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("roleid");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Rolename)
                .HasMaxLength(100)
                .HasColumnName("rolename");
        });

        modelBuilder.Entity<Roleentitymapping>(entity =>
        {
            entity.HasKey(e => e.Roleentitymappingid).HasName("roleentitymapping_pk");

            entity.ToTable("roleentitymapping");

            entity.Property(e => e.Roleentitymappingid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("roleentitymappingid");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Entityid).HasColumnName("entityid");
            entity.Property(e => e.Rolemapid).HasColumnName("rolemapid");

            entity.HasOne(d => d.Rolemap).WithMany(p => p.Roleentitymappings)
                .HasForeignKey(d => d.Rolemapid)
                .HasConstraintName("roleentitymapping_rolemapping_fk");
        });

        modelBuilder.Entity<Rolemapping>(entity =>
        {
            entity.HasKey(e => e.Rolemapid).HasName("rolemapping_pk");

            entity.ToTable("rolemapping");

            entity.Property(e => e.Rolemapid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("rolemapid");
            entity.Property(e => e.Createdon)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdon");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Objid).HasColumnName("objid");
            entity.Property(e => e.Orderno).HasColumnName("orderno");
            entity.Property(e => e.Permissionid).HasColumnName("permissionid");
            entity.Property(e => e.Roleid).HasColumnName("roleid");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("usermaster_pkey");

            entity.ToTable("user");

            entity.Property(e => e.Userid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("userid");
            entity.Property(e => e.Active)
                .HasDefaultValueSql("'1'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("active");
            entity.Property(e => e.Deleted)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("deleted");
            entity.Property(e => e.Isldapuser)
                .HasDefaultValueSql("'0'::\"bit\"")
                .HasColumnType("bit(1)")
                .HasColumnName("isldapuser");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
            entity.Property(e => e.Useremailid)
                .HasMaxLength(255)
                .HasColumnName("useremailid");
            entity.Property(e => e.Userfirstname)
                .HasMaxLength(50)
                .HasColumnName("userfirstname");
            entity.Property(e => e.Userlastname)
                .HasMaxLength(50)
                .HasColumnName("userlastname");
            entity.Property(e => e.Usermobilenumber)
                .HasMaxLength(10)
                .HasColumnName("usermobilenumber");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");

            entity.HasOne(d => d.UsernameNavigation).WithMany(p => p.Users)
                .HasPrincipalKey(p => p.Employeeloginid)
                .HasForeignKey(d => d.Username)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_username_fkey");
        });

        modelBuilder.Entity<Usersession>(entity =>
        {
            entity.HasKey(e => e.Usersessionid).HasName("usersession_pk");

            entity.ToTable("usersession");

            entity.Property(e => e.Usersessionid)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("usersessionid");
            entity.Property(e => e.Application)
                .HasColumnType("character varying")
                .HasColumnName("application");
            entity.Property(e => e.Culture)
                .HasMaxLength(50)
                .HasColumnName("culture");
            entity.Property(e => e.Deleted)
                .HasDefaultValue(false)
                .HasColumnName("deleted");
            entity.Property(e => e.Logintime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("logintime");
            entity.Property(e => e.Logouttime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("logouttime");
            entity.Property(e => e.Sessionid).HasColumnName("sessionid");
            entity.Property(e => e.Useragent)
                .HasColumnType("character varying")
                .HasColumnName("useragent");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
            entity.Property(e => e.Workstation)
                .HasMaxLength(100)
                .HasColumnName("workstation");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

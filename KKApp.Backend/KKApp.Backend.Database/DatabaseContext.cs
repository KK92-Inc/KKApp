// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
// using KKApp.Backend.Domain.Entities.Users;
// using KKApp.Backend.Domain.Entities;
// using KKApp.Backend.Domain.Entities.Reviews;
// using KKApp.Backend.Domain.Relations;
// using KKApp.Backend.Domain.Entities.Projects;
// using KKApp.Backend.Domain.Entities.Events;
// using KKApp.Backend.Domain.Entities.Apply;

// ============================================================================

namespace KKApp.Backend.Database;

/// <inheritdoc />
public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
#nullable disable
    // public DbSet<Domain.Entities.System> System { get; set; }
    public DbSet<User> Users { get; set; }
    // public DbSet<SshKey> SshKeys { get; set; }
    // public DbSet<Details> Details { get; set; }
    // public DbSet<Comment> Comments { get; set; }
    // public DbSet<Cursus> Cursi { get; set; }
    public DbSet<Project> Projects { get; set; }
    // public DbSet<Workspace> Workspaces { get; set; }
    // public DbSet<Goal> Goals { get; set; }
    // public DbSet<UserProject> UserProjects { get; set; }
    // public DbSet<UserCursus> UserCursi { get; set; }
    // public DbSet<UserGoal> UserGoals { get; set; }
    // public DbSet<Rubric> Rubrics { get; set; }
    // public DbSet<RubricVariant> RubricsVariants { get; set; }
    // public DbSet<Review> Reviews { get; set; }
    // public DbSet<ReviewRound> ReviewRounds { get; set; }
    // public DbSet<Annotation> Annotations { get; set; }
    // public DbSet<GitInfo> GitInfo { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    // public DbSet<Spotlight> Spotlights { get; set; }
    // public DbSet<SpotlightDismissal> SpotlightDismissals { get; set; }
    // public DbSet<Member> Members { get; set; }
    // public DbSet<UserProjectTransaction> UserProjectTransactions { get; set; }
    // public DbSet<Application> Applications { get; set; }
    // public DbSet<Event> Events { get; set; }
    // public DbSet<EventFeedback> EventFeedbacks { get; set; }
    // public DbSet<Kickoff> Kickoffs { get; set; }
    // public DbSet<Freeze> Freezes { get; set; }
    // public DbSet<Trial> Trials { get; set; }
    // public DbSet<UserTrial> UserTrials { get; set; }

    // Admissions
    // public DbSet<CheckIn> CheckIns { get; set; }
    // public DbSet<CheckInRegistration> CheckInRegistrations { get; set; }
    // public DbSet<OpenDay> OpenDays { get; set; }
    // public DbSet<OpenDayRegistration> OpenDayRegistrations { get; set; }

    // // Joins
    // public DbSet<GoalProject> GoalProject { get; set; }
    // public DbSet<CursusGoal> CursusGoal { get; set; }
    // public DbSet<UserCursusGoal> UserCursusGoal { get; set; }
    // public DbSet<UserEvent> UserEvent { get; set; }
#nullable restore
}
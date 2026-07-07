using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<JobRole> JobRoles { get; set; }
        public DbSet<QuestionBank> QuestionBanks { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<CandidateAnswer> CandidateAnswers { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<AssessmentResult> AssessmentResults { get; set; }
        public DbSet<Violation> Violations { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<CandidateProfile> CandidateProfiles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(e => e.JobRole)
                    .WithMany(j => j.Candidates)
                    .HasForeignKey(e => e.JobRoleId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.CandidateProfile)
                    .WithOne(c => c.User)
                    .HasForeignKey<CandidateProfile>(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Assessment)
                    .WithOne(a => a.Candidate)
                    .HasForeignKey<Assessment>(a => a.CandidateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<JobRole>(entity =>
            {
                entity.HasIndex(e => e.RoleName).IsUnique();
            });

            builder.Entity<QuestionBank>(entity =>
            {
                entity.HasOne(e => e.JobRole)
                    .WithMany(j => j.QuestionBanks)
                    .HasForeignKey(e => e.JobRoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Question>(entity =>
            {
                entity.HasOne(e => e.QuestionBank)
                    .WithMany(q => q.Questions)
                    .HasForeignKey(e => e.QuestionBankId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Assessment>(entity =>
            {
                entity.HasOne(e => e.JobRole)
                    .WithMany(j => j.Assessments)
                    .HasForeignKey(e => e.JobRoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<AssessmentResult>(entity =>
            {
                entity.HasOne(e => e.Assessment)
                    .WithOne(a => a.AssessmentResult)
                    .HasForeignKey<AssessmentResult>(e => e.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Candidate)
                    .WithMany(c => c.AssessmentResults)
                    .HasForeignKey(e => e.CandidateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CandidateAnswer>(entity =>
            {
                entity.HasOne(e => e.Assessment)
                    .WithMany(a => a.CandidateAnswers)
                    .HasForeignKey(e => e.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Question)
                    .WithMany(q => q.CandidateAnswers)
                    .HasForeignKey(e => e.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Violation>(entity =>
            {
                entity.HasOne(e => e.Assessment)
                    .WithMany(a => a.Violations)
                    .HasForeignKey(e => e.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Interview>(entity =>
            {
                entity.HasOne(e => e.Candidate)
                    .WithMany(c => c.Interviews)
                    .HasForeignKey(e => e.CandidateId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Interviewer)
                    .WithMany()
                    .HasForeignKey(e => e.InterviewerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.JobRole)
                    .WithMany()
                    .HasForeignKey(e => e.JobRoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Feedback>(entity =>
            {
                entity.HasOne(e => e.Candidate)
                    .WithMany(c => c.Feedbacks)
                    .HasForeignKey(e => e.CandidateId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.JobRole)
                    .WithMany()
                    .HasForeignKey(e => e.JobRoleId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Notification>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CandidateProfile>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
            });

            builder.Entity<SystemSetting>(entity =>
            {
                entity.HasIndex(e => e.SettingKey).IsUnique();
            });
        }
    }
}

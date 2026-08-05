using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using backend_mssql.Models;

namespace backend_mssql.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        // survey toolkit, framework, from the NHSS, including 'components'
        public DbSet<Component> Components => Set<Component>();
        public DbSet<Function> Functions => Set<Function>();
        public DbSet<Standard> Standards => Set<Standard>();
        public DbSet<Criterion> Criteria => Set<Criterion>();
        public DbSet<Compliance> Compliance => Set<Compliance>();
        public DbSet<Evidence> Evidence => Set<Evidence>();

        // Geographic location of the healthcare facility
        public DbSet<Region> Regions => Set<Region>();
        public DbSet<Province> Provinces => Set<Province>();
        public DbSet<District> Districts => Set<District>();

        // Healthcare facility details
        public DbSet<Level> Levels => Set<Level>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Organisation> Organizations => Set<Organisation>();
        public DbSet<CreditationStatus> CreditationStatus => Set<CreditationStatus>();
        public DbSet<Facility> Facilities => Set<Facility>();

        // User accounts and roles
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

        // Scores and risk assessment
        public DbSet<Score> Scores => Set<Score>();
        public DbSet<RiskRating> Risk => Set<RiskRating>();

        // Surveys, assessments, and results
        public DbSet<CertStatus> CertStatus => Set<CertStatus>();
        public DbSet<Specialisation> Specialisation => Set<Specialisation>();
        public DbSet<Surveyor> Surveyors => Set<Surveyor>();
        public DbSet<SurveyType> SurveyType => Set<SurveyType>();
        public DbSet<Survey> Surveys => Set<Survey>();

        public DbSet<SurveyAssessment> Assessments => Set<SurveyAssessment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Component>().HasKey(c => c.componentId);
            modelBuilder.Entity<Function>().HasKey(f => f.functionId);

            modelBuilder.Entity<Standard>().HasKey(s => s.standardId);
            modelBuilder.Entity<Standard>()
                .HasOne(s => s.Component)
                .WithMany(c => c.Standards)
                .HasForeignKey(s => s.componentId);

            modelBuilder.Entity<Standard>()
                .HasOne(s => s.Function)
                .WithMany(f => f.Standards)
                .HasForeignKey(s => s.functionId);

            modelBuilder.Entity<Criterion>().HasKey(c => c.criterionId);
            modelBuilder.Entity<Criterion>()
                .HasOne(c => c.Standard)
                .WithMany(s => s.Criteria)
                .HasForeignKey(c => c.standardId);

            modelBuilder.Entity<Compliance>().HasKey(c => c.complianceId);
            modelBuilder.Entity<Compliance>()
                .HasOne(c => c.Criterion)
                .WithMany(cr => cr.Compliance)
                .HasForeignKey(c => c.criterionId);

            modelBuilder.Entity<Evidence>().HasKey(e => e.evidenceId);
            modelBuilder.Entity<Evidence>()
                .HasOne(e => e.Compliance)
                .WithMany(c => c.Evidence)
                .HasForeignKey(e => e.complianceId);

            modelBuilder.Entity<Region>().HasKey(r => r.regionId);
            modelBuilder.Entity<Province>().HasKey(p => p.provinceId);
            modelBuilder.Entity<Province>()
                .HasOne(p => p.Region)
                .WithMany(r => r.Provinces)
                .HasForeignKey(p => p.regionId);

            modelBuilder.Entity<District>().HasKey(d => d.districtId);
            modelBuilder.Entity<District>()
                .HasOne(d => d.Province)
                .WithMany(p => p.Districts)
                .HasForeignKey(d => d.provinceId);

            modelBuilder.Entity<Score>().HasKey(s => s.scoreId);
            modelBuilder.Entity<Score>()
                .HasMany(s => s.SurveyAssessments)
                .WithOne(sa => sa.Score)
                .HasForeignKey(sa => sa.scoreId);

            modelBuilder.Entity<RiskRating>().HasKey(r => r.riskId);
            modelBuilder.Entity<RiskRating>()
                .HasMany(r => r.SurveyAssessments)
                .WithOne(sa => sa.riskRating)
                .HasForeignKey(sa => sa.riskId);
                
            modelBuilder.Entity<Standard>()
                .HasMany(s => s.SurveyAssessments)
                .WithOne(sa => sa.Standard)
                .HasForeignKey(sa => sa.standardId);

            modelBuilder.Entity<Specialisation>().HasKey(s => s.specialisationId);
            modelBuilder.Entity<Criterion>()
                .HasMany(c => c.SurveyAssessments)
                .WithOne(sa => sa.Criterion)
                .HasForeignKey(sa => sa.criteriaId);

            modelBuilder.Entity<Surveyor>().HasKey(s => s.surveyorId);
            modelBuilder.Entity<Surveyor>()
                .HasMany(s => s.SurveyAssessments)
                .WithOne(sa => sa.Surveyor)
                .HasForeignKey(sa => sa.surveyorId);

            modelBuilder.Entity<SurveyType>().HasKey(s => s.surveyTypeId);

            modelBuilder.Entity<Survey>().HasKey(s => s.surveyId);
            modelBuilder.Entity<Survey>()
                .HasOne(f => f.Facility)
                .WithMany(f => f.Surveys)
                .HasForeignKey(f => f.facilityId);

            modelBuilder.Entity<Survey>()
                .HasOne(st => st.SurveyType)
                .WithMany(s => s.Surveys)
                .HasForeignKey(s => s.surveyTypeId);

            modelBuilder.Entity<Survey>()
                .HasOne(s => s.Surveyor)
                .WithMany(s => s.Surveys)
                .HasForeignKey(s => s.surveyorId);

            modelBuilder.Entity<SurveyAssessment>().HasKey(a => a.assessmentId);

            modelBuilder.Entity<SurveyAssessment>()
                .HasOne(sa => sa.Survey)
                .WithMany(s => s.SurveyAssessments)
                .HasForeignKey(sa => sa.surveyId);

            modelBuilder.Entity<SurveyAssessment>()
                .HasOne(c => c.Component)
                .WithMany(c => c.SurveyAssessments)
                .HasForeignKey(sa => sa.componentId);

            modelBuilder.Entity<SurveyAssessment>()
                .HasOne(sa => sa.Standard)
                .WithMany(s => s.SurveyAssessments)
                .HasForeignKey(sa => sa.standardId);

            modelBuilder.Entity<SurveyAssessment>()
                .HasOne(sa => sa.Criterion)
                .WithMany(c => c.SurveyAssessments)
                .HasForeignKey(sa => sa.criteriaId);

            modelBuilder.Entity<SurveyAssessment>()
                .HasOne(c => c.Compliance)
                .WithMany(c => c.SurveyAssessments)
                .HasForeignKey(sa => sa.complianceId);

            modelBuilder.Entity<SurveyAssessment>()
                .HasOne(sa => sa.Evidence)
                .WithMany(e => e.SurveyAssessments)
                .HasForeignKey(sa => sa.evidenceId);
            
            modelBuilder.Entity<Facility>().HasKey(f => f.facilityId);
            modelBuilder.Entity<Facility>()
                .HasOne(f => f.Level)
                .WithMany(l => l.Facilities)
                .HasForeignKey(f => f.levelId);

            modelBuilder.Entity<Facility>()
                .HasOne(f => f.District)
                .WithMany(d => d.Facilities)
                .HasForeignKey(f => f.districtId);

            modelBuilder.Entity<Facility>()
                .HasOne(f => f.Organisation)
                .WithMany(o => o.Facilities)
                .HasForeignKey(f => f.organisationId);

            modelBuilder.Entity<Facility>()
                .HasOne(f => f.Status)
                .WithMany(s => s.Facilities)
                .HasForeignKey(f => f.statusId);

            modelBuilder.Entity<Role>().HasKey(r => r.roleId);
            modelBuilder.Entity<User>().HasKey(u => u.userId);
            modelBuilder.Entity<User>()
                .HasOne(u => u.Roles)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.roleId);

            modelBuilder.Entity<UserAccount>().HasKey(a => a.accountId);
            modelBuilder.Entity<UserAccount>()
                .HasOne(a => a.User)
                .WithOne(u => u.UserAccounts)
                .HasForeignKey<UserAccount>(a => a.userId);

            modelBuilder.Entity<UserAccount>()
                .HasOne(a => a.Organisations)
                .WithMany(o => o.UserAccounts)
                .HasForeignKey(a => a.organisationId);

            modelBuilder.Entity<CertStatus>().HasKey(c => c.certStatusId);
            modelBuilder.Entity<Specialisation>().HasKey(s => s.specialisationId);
            modelBuilder.Entity<Specialisation>()
                .HasMany(s => s.Surveyors)
                .WithMany(s => s.Specialisations);

            modelBuilder.Entity<Surveyor>().HasKey(s => s.surveyorId);
            modelBuilder.Entity<Surveyor>()
                .HasOne(s => s.CertStatus)
                .WithMany(c => c.Surveyors)
                .HasForeignKey(s => s.certStatusId);

            modelBuilder.Entity<AssessmentResult>().HasKey(ar => ar.resultId);
            modelBuilder.Entity<AssessmentResult>()
                .HasOne(ar => ar.SurveyAssessment)
                .WithOne(sa => sa.AssessmentResult);
        }
    }
}
namespace Aims.Models
{
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;
    using Areas.ModAmrefOffice.Models;
    using Areas.ModBusinessPlan.Models;
    using Areas.ModDonor.Models;
    using Areas.ModFundraise.Models;
    using Areas.ModFundraising.Models;
    using Areas.ModIndicator.Models;
    using Areas.ModLocation.Models;
    using Areas.ModMonitoring.Models.Actuals;
    using Areas.ModMonitoring.Models.APDIndicatorReport;
    using Areas.ModMonitoring.Models.IndicatorReports;
    using Areas.ModMonitoring.Models.ProjectReportTool;
    using Areas.ModMonitoring.Models.Targets;
    using Areas.ModProject.Models;
    using Areas.ModProposal.Models;
    using Areas.ModRAWB.Models;
    using Areas.ModTraining.Models;
    using Web.Areas.ModAmrefOffice.Models;
    using Web.Areas.ModMonitoring.Models;
    using Web.Areas.ModProject.Models;
    using Web.Areas.ModBusinessPlan.Models;
    using Web.Areas.ModProposal.Models;
    using Web.Models;
    using Web.Areas.ModIndicator.Models;
    using Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan;

    public class AimsDataContext : DbContext
    {
        public AimsDataContext()
            : base("Aims")
        {
            //       DbContextUtils<AimsDataContext>.Setinitializer(new MigrateDatabaseToLatestVersion<AimsDataContext, Web.Migrations.Configuration>());
        }


        public DbSet<ManagementUnitAdmin> ManagementUnitAdmins { get; set; }
        public DbSet<TrainingAdmin> TrainingAdmins { get; set; }
        public DbSet<ProposalManager> ProposalManagers { get; set; }
        public DbSet<ProjectAttribute> ProjectAttributes { get; set; }
        public DbSet<ProjectLesson> ProjectLessons { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Simulator> Simulators { get; set; }

        public DbSet<TbpIndicatorSubIndicator> TbpIndicatorSubIndicators { get; set; }
        public DbSet<StrategicDirectionObjectiveIndicator> StrategicDirectionObjectiveIndicators { get; set; }

        public DbSet<IndicatorMeasureType> IndicatorMeasureTypes { get; set; }

        public DbSet<ProjectIndicatorSubIndicator> ProjectIndicatorSubIndicators { get; set; }
        public DbSet<OfficeIndicatorSubIndicator> OfficeIndicatorSubIndicators { get; set; }

        public DbSet<ProgramIndicatorSubIndicator> ProgramIndicatorSubIndicators { get; set; }

        public DbSet<IndicatorSubIndicator> IndicatorSubIndicators { get; set; }

        public DbSet<ProposalReviewer> ProposalReviewers { get; set; }

        public DbSet<ApproveDepartmentUpdate> ApproveDepartmentUpdates { get; set; }

        public DbSet<ApproveProjectMonthlyActual> ApproveProjectMonthlyActuals { get; set; }

        public DbSet<ProposalReviewerComment> ProposalReviewerComments { get; set; }

        public DbSet<ProjectStrategicObjective> ProjectStrategicObjectives { get; set; }

        public DbSet<DepartmentIndicatorValue> DepartmentIndicatorValues { get; set; }
        public DbSet<ProposalAssistantReviewer> ProposalAssistantReviewers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SuperAdmin> SuperAdmins { get; set; }
        public DbSet<CountryAdmin> CountryAdmins { get; set; }
        public DbSet<ProposalUserGroup> ProposalUserGroups { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Person> People { get; set; }

        public DbSet<ProjectIndicatorValue> ProjectIndicatorValues { get; set; }


        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<ProjectRole> ProjectRoles { get; set; }
        public DbSet<ProjectUserGroup> ProjectUserGroups { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectStatus> ProjectStatus { get; set; }
        public DbSet<ProjectRecepientType> ProjectRecepientTypes { get; set; }
        public DbSet<FriendOfAmrefContact> FriendOfAmrefContacts { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<CountryStatus> CountryStatus { get; set; }
        public DbSet<BusinessPlan> BusinessPlans { get; set; }
        public DbSet<BusinessPlanStatus> BusinessPlanStatus { get; set; }
        public DbSet<HealthSystemBlock> HealthSystemBlocks { get; set; }
        public DbSet<Proposal> Proposals { get; set; }
        public DbSet<ProposalFeedback> ProposalFeedbacks { get; set; }
        public DbSet<ProposalDonor> ProposalDonors { get; set; }
        //public DbSet<ProjectC>

        //  public DbSet<ProjectDocumentCategory> ProjectDocumentCategory { get; set; }

        public DbSet<MessageType> MessageTypes { get; set; }
        public DbSet<PersonNotification> PersonNotifications { get; set; }

        public DbSet<ProjectIndicatorAggregator> ProjectIndicatorAggregators { get; set; }

        public DbSet<OfficeMonitoringIndicator> OfficeMonitoringIndicators { get; set; }

        public DbSet<ProgramMonitoringIndicator> ProgramMonitoringIndicators { get; set; }

        public DbSet<BusinessPlanKeyResult> BusinessPlanKeyResults { get; set; }

        public DbSet<BusinessPlanKeyIntervention> BusinessPlanKeyInterventions { get; set; }

        public DbSet<KeyInterventionArea> KeyInterventionAreas { get; set; }

        public DbSet<Programme> Programmes { get; set; }

        public DbSet<ProjectInterventionArea> ProjectInterventionAreas { get; set; }

        public DbSet<ProgramInterventionArea> ProgramInterventionAreas { get; set; }
        public DbSet<OfficeInterventionArea> OfficeInterventionAreas { get; set; }

        public DbSet<OfficeProgramIndicator> OfficeProgramIndicators { get; set; }


        public DbSet<ProposalCorecepient> ProposalCorecepients { get; set; }
        public DbSet<Donor> Donors { get; set; }
        public DbSet<ProposalImplementingOffice> ProposalImplementingOffices { get; set; }
        public DbSet<AmrefOffice> AmrefOffices { get; set; }
        public DbSet<ProposalLocation> ProposalLocations { get; set; }
        public DbSet<ProposalObjective> ProposalObjectives { get; set; }
        public DbSet<ProposalStatus> ProposalStatus { get; set; }
        public DbSet<AggregatorDisaggregator> AggregatorDisaggregators { get; set; }
        public DbSet<ProposalStrategicDirection> ProposalStrategicDirections { get; set; }
        public DbSet<StrategicDirection> StrategicDirections { get; set; }
        public DbSet<ProposalSubmission> ProposalSubmissions { get; set; }
        public DbSet<ProposalSubmissionType> ProposalSubmissionTypes { get; set; }
        public DbSet<ProposalSubmittingOffice> ProposalSubmittingOffices { get; set; }
        public DbSet<ProposalSupportOffice> ProposalSupportOffices { get; set; }
        public DbSet<AmrefOfficeType> AmrefOfficeTypes { get; set; }
        public DbSet<ReportTemplateIndicatorAggregator> ReportTemplateIndicatorAggregator { get; set; }
        public DbSet<FinancialYear> FinancialYears { get; set; }
        public DbSet<DonorCategoryType> DonorCategoryTypes { get; set; }
        public DbSet<BusinessPlanHealthSystemBlock> BusinessPlanHealthSystemBlocks { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<BusinessPlanStrategicDirection> BusinessPlanStrategicDirections { get; set; }

        public DbSet<StrategicDirectionObjective> StrategicDirectionObjectives { get; set; }

        // public DbSet<ProjectAttribute> ProjectAttributes { get; set; }
        public DbSet<ProjectAttributeType> ProjectAttributeTypes { get; set; }
        public DbSet<ProjectCountry> ProjectCountries { get; set; }
        public DbSet<ProjectDocument> ProjectDocuments { get; set; }
        public DbSet<ProjectDonor> ProjectDonors { get; set; }
        public DbSet<ProjectHeathSystemBlock> ProjectHeathSystemBlocks { get; set; }
        public DbSet<ProjectLocation> ProjectLocations { get; set; }
        public DbSet<ProjectPartner> ProjectPartners { get; set; }
        public DbSet<ProjectStrategicDirection> projectStrategicDirections { get; set; }
        public DbSet<ProjectSupportOffice> ProjectSupportOffices { get; set; }
        public DbSet<ProjectOutput> ProjectOutputs { get; set; }
        public DbSet<ProjectInnovation> ProjectInnovations { get; set; }
        public DbSet<ProjectResearchQuestion> ProjectResearchQuestions { get; set; }
        public DbSet<ProjectOutcome> ProjectOutcomes { get; set; }
        public DbSet<ProjectObjective> ProjectObjectives { get; set; }

        public DbSet<ProjectCoRecepient> ProjectCoRecepients { get; set; }

        public DbSet<ProjectActivity> ProjectActivities { get; set; }

        public DbSet<ProjectChallenge> ProjectChallenges { get; set; }
        public DbSet<ProjectAnnualBudget> ProjectAnnualBudgets { get; set; }
        public DbSet<ProjectAchievement> ProjectAchievements { get; set; }
        public DbSet<LocationLevel> LocationLevels { get; set; }
        public DbSet<LocationType> LocationTypes { get; set; }
        //public DbSet<Activity> Activities { get; set; }

        public DbSet<AccountCategory> AccountCategories { get; set; }
        public DbSet<AccountCategoryCode> AccountCategoryCodes { get; set; }
        public DbSet<AccountCategoryCodeType> AccountCategoryCodeTypes { get; set; }
        public DbSet<ActivityDescription> ActivityDescriptions { get; set; }
        public DbSet<ActivityDescriptionCode> ActivityDescriptionCodes { get; set; }
        public DbSet<ActivityDescriptionCodeType> ActivityDescriptionCodeTypes { get; set; }
        public DbSet<Workplan> Workplans { get; set; }
        public DbSet<BusinessPlanObjective> BusinessPlanObjectives { get; set; }
        public DbSet<UserGroup> UserGroup { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<IndicatorManager> IndicatorManagers { get; set; }
        public DbSet<HQAdmin> HQAdmins { get; set; }


        public DbSet<AccountDescription> AccountDescriptions { get; set; }
        public DbSet<WorkplanNumbers> WorkplanNumbers { get; set; }
        public DbSet<ProjectImplementingOffice> ProjectImplementingOffices { get; set; }


        public DbSet<BusinessPlanFocusArea> BusinessPlanFocusAreas { get; set; }
        public DbSet<FocusArea> FocusAreas { get; set; }
        public DbSet<CourseAttributeType> CourseAttributeTypes { get; set; }
        public DbSet<CourseType> CourseTypes { get; set; }
        public DbSet<CourseUnitType> CourseUnitTypes { get; set; }
        public DbSet<StudentAttributeType> StudentAttributeTypes { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Tutor> Tutors { get; set; }
        public DbSet<TutorAttributeType> TutorAttributeTypes { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<PartnerAttributeType> PartnerAttributeTypes { get; set; }
        public DbSet<Sponsor> Sponsors { get; set; }
        public DbSet<StudentCourseAdmission> StudentCourseAdmissions { get; set; }
        public DbSet<StudentCourseSponsor> StudentCourseSponsors { get; set; }
        public DbSet<CourseUnitRegistration> CourseUnitRegistrations { get; set; }
        public DbSet<StudentCourseInvoice> StudentCourseInvoices { get; set; }

        //public DbSet<StudentExamScore> StudentExamScores { get; set; }

        public DbSet<ExamSeries> ExamSeries { get; set; }
        public DbSet<CourseSubExam> CourseSubExams { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<SubjectTutor> SubjectTutors { get; set; }
        public DbSet<TutorAttribute> TutorAttributes { get; set; }
        public DbSet<PartnerApportionment> PartnerApportionments { get; set; }
        public DbSet<CourseIntakePartnerApportionment> CourseIntakePartnerApportionments { get; set; }
        public DbSet<StudentAttribute> StudentAttributes { get; set; }
        public DbSet<PartnerAttribute> PartnerAttributes { get; set; }
        public DbSet<ManagingUnit> ManagingUnits { get; set; }
        public DbSet<CoursePartner> CoursePartners { get; set; }
        public DbSet<CourseIntake> CourseIntakes { get; set; }
        public DbSet<CourseExam> CourseExams { get; set; }
        public DbSet<CourseUnit> CourseUnits { get; set; }
        public DbSet<CourseAttribute> CourseAttributes { get; set; }
        public DbSet<FrAction> FrActions { get; set; }
        public DbSet<FriendOfAmref> FriendOfAmrefs { get; set; }
        public DbSet<FriendOfAmrefType> FriendOfAmrefTypes { get; set; }
        public DbSet<ContactType> ContactTypes { get; set; }
        public DbSet<UnitSubject> UnitSubjects { get; set; }

        //    public DbSet<StudentCourseAdmission> StudentCourseAdmissions { get; set; }


        public DbSet<ProgramProposal> ProgramProposals { get; set; }

        public DbSet<ProgramProject> ProgramProjects { get; set; }
        public DbSet<FeeItem> FeeItems { get; set; }
        public DbSet<SponsorAddress> SponsorAddresses { get; set; }
        public DbSet<SponsorAttribute> SponsorAttributes { get; set; }
        public DbSet<SponsorAddressType> SponsorAddressTypes { get; set; }
        public DbSet<CourseUnitIntake> CourseUnitIntakes { get; set; }
        public DbSet<PartnerContact> PartnerContacts { get; set; }
        public DbSet<SponsorAttributeType> SponsorAttributeTypes { get; set; }
        public DbSet<PartnerContactType> PartnerContactTypes { get; set; }
        public DbSet<StudentCertificate> StudentCertificates { get; set; }
        public DbSet<StudentContact> StudentContacts { get; set; }
        public DbSet<StudentContactType> StudentContactTypes { get; set; }

        // public DbSet<MigDonorList> MigDonorLists { get; set; }


        public DbSet<Objective> Objectives { get; set; }
        public DbSet<Agency> Agencies { get; set; }
        public DbSet<AgencyStatus> AgencyStatus { get; set; }
        public DbSet<Aggregator> Aggregators { get; set; }
        public DbSet<DataFrequency> DataFrequencies { get; set; }
        public DbSet<Disaggregator> Disaggregators { get; set; }
        public DbSet<Indicator> Indicators { get; set; }
        public DbSet<IndicatorDisaggregator> IndicatorDisaggregators { get; set; }
        public DbSet<IndicatorStatus> IndicatorStatus { get; set; }
        public DbSet<IndicatorAlias> IndicatorAlias { get; set; }
        public DbSet<HealthSystemBlockIndicator> HealthSystemBlockIndicators { get; set; }
        public DbSet<IndicatorReference> IndicatorReferences { get; set; }
        public DbSet<StrategicDirectionIndicator> StrategicDirectionIndicators { get; set; }
        public DbSet<IndicatorTarget> IndicatorTargets { get; set; }

        //    public DbSet<HealthSystemBlock> HealthSystemBlockIndicators { get; set; }

        public DbSet<IndicatorType> IndicatorTypes { get; set; }
        public DbSet<ProjectIndicator> ProjectIndicators { get; set; }
        public DbSet<IndicatorAggregator> IndicatorAggregators { get; set; }
        public DbSet<OrganisationContact> OrganisationContacts { get; set; }
        public DbSet<OrganisationActivity> OrganisationActivities { get; set; }
        public DbSet<FriendOfAmrefOrganisationContactPerson> FriendOfAmrefOrganisationContactPersons { get; set; }
        public DbSet<Organisation> Organisations { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<FriendOfAmrefExternalContact> FriendOfAmrefExternalContacts { get; set; }
        public DbSet<ProjectIndicatorReportTemplate> ProjectIndicatorReportTemplates { get; set; }
        public DbSet<IndicatorReportTemplate> IndicatorReportTemplates { get; set; }
        public DbSet<ReportTemplateIndicator> ReportTemplateIndicators { get; set; }
        public DbSet<AnnualTarget> AnnualTargets { get; set; }
        public DbSet<SemiAnnualTarget> SemiAnnualTargets { get; set; }
        public DbSet<QuarterlyTarget> QuarterlyTargets { get; set; }
        public DbSet<MonthlyTarget> MonthlyTargets { get; set; }
        public DbSet<WeeklyTarget> WeeklyTargets { get; set; }
        public DbSet<AnnualActual> AnnualActuals { get; set; }
        public DbSet<SemiAnnualActual> SemiAnnualActuals { get; set; }
        public DbSet<QuarterlyActual> QuarterlyActuals { get; set; }
        public DbSet<MonthlyActual> MonthlyActuals { get; set; }
        public DbSet<WeeklyActual> WeeklyActuals { get; set; }
        public DbSet<IndicatorValue> IndicatorValues { get; set; }
        public DbSet<Target> Targets { get; set; }
        public DbSet<TargetIndicator> TargetIndicators { get; set; }


        public DbSet<Theme> Themes { get; set; }
        public DbSet<DepartmentThemeIndicator> DepartmentThemeIndicators { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<EvaluationResult> EvaluationResults { get; set; }
        public DbSet<EvaluationType> EvaluationTypes { get; set; }
        public DbSet<ProjectEvaluation> ProjectEvaluations { get; set; }
        public DbSet<OfficeDepartment> OfficeDepartments { get; set; }
        public DbSet<ThematicReport> ThematicReport { get; set; }
        public DbSet<OfficeProgram> OfficePrograms { get; set; }

        public DbSet<FocusAreaIndicator> FocusAreaIndicators { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            //modelBuilder.Entity<MonthlyActual>()
            //    .HasRequired(i => i.Indicators)
            //    .WithRequiredDependent()
            //    .WillCascadeOnDelete(false);

            //modelBuilder.Entity<MonthlyActual>()
            //   .HasRequired(p => p.Projects)
            //   .WithRequiredDependent()
            //   .WillCascadeOnDelete(false);

            //modelBuilder.Entity<MonthlyActual>()
            //   .HasRequired(a => a.Aggregators)
            //  .WithRequiredDependent()
            //   .WillCascadeOnDelete(true);

            //modelBuilder.Entity<MonthlyActual>()
            //   .HasRequired(id => id.IndicatorDisaggregators)
            //   .WithRequiredDependent()
            //   .WillCascadeOnDelete(false);
        }
    }
}
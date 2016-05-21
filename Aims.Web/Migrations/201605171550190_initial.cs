namespace Aims.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AccountCategories",
                c => new
                    {
                        accountCategoryId = c.Guid(nullable: false),
                        categoryName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryId);
            
            CreateTable(
                "dbo.AccountCategoryCodes",
                c => new
                    {
                        accountCategoryCodeId = c.Guid(nullable: false),
                        accountCategoryCodeTypeId = c.Guid(nullable: false),
                        accountCategoryId = c.Guid(nullable: false),
                        codeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryCodeId)
                .ForeignKey("dbo.AccountCategories", t => t.accountCategoryId)
                .ForeignKey("dbo.AccountCategoryCodeTypes", t => t.accountCategoryCodeTypeId)
                .Index(t => t.accountCategoryCodeTypeId)
                .Index(t => t.accountCategoryId);
            
            CreateTable(
                "dbo.AccountCategoryCodeTypes",
                c => new
                    {
                        accountCategoryCodeTypeId = c.Guid(nullable: false),
                        accountCategoryCodeTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryCodeTypeId);
            
            CreateTable(
                "dbo.AccountDescriptions",
                c => new
                    {
                        accountDescriptionId = c.Guid(nullable: false),
                        accountCategoryId = c.Guid(nullable: false),
                        accountDescritionName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountDescriptionId)
                .ForeignKey("dbo.AccountCategories", t => t.accountCategoryId)
                .Index(t => t.accountCategoryId);
            
            CreateTable(
                "dbo.ActivityDescriptionCodes",
                c => new
                    {
                        activityDescriptionCodeId = c.Guid(nullable: false),
                        activityDescriptionCodeTypeId = c.Guid(nullable: false),
                        activityDescriptionId = c.Guid(nullable: false),
                        codeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionCodeId)
                .ForeignKey("dbo.ActivityDescriptionCodeTypes", t => t.activityDescriptionCodeTypeId)
                .ForeignKey("dbo.ActivityDescriptions", t => t.activityDescriptionId)
                .Index(t => t.activityDescriptionCodeTypeId)
                .Index(t => t.activityDescriptionId);
            
            CreateTable(
                "dbo.ActivityDescriptionCodeTypes",
                c => new
                    {
                        activityDescriptionCodeTypeId = c.Guid(nullable: false),
                        activityDescriptionCodeTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionCodeTypeId);
            
            CreateTable(
                "dbo.ActivityDescriptions",
                c => new
                    {
                        activityDescriptionId = c.Guid(nullable: false),
                        activityDescriptionName = c.String(nullable: false),
                        actvityCosted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionId);
            
            CreateTable(
                "dbo.ActivityLogs",
                c => new
                    {
                        activityLogId = c.Guid(nullable: false),
                        ObjectName = c.String(),
                        userIdentity = c.String(),
                        activityTime = c.DateTime(nullable: false),
                        activity = c.String(),
                        recordId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.activityLogId);
            
            CreateTable(
                "dbo.Agencies",
                c => new
                    {
                        agencyId = c.Guid(nullable: false),
                        agencyName = c.String(nullable: false),
                        agencyStatusId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.agencyId)
                .ForeignKey("dbo.AgencyStatus", t => t.agencyStatusId)
                .Index(t => t.agencyStatusId);
            
            CreateTable(
                "dbo.AgencyStatus",
                c => new
                    {
                        agencyStatusId = c.Guid(nullable: false),
                        agencyStatusName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.agencyStatusId);
            
            CreateTable(
                "dbo.AggregatorDisaggregators",
                c => new
                    {
                        aggregatorDisaggregatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        disaggregator2 = c.Guid(nullable: false),
                        order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.aggregatorDisaggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId)
                .Index(t => t.aggregatorId)
                .Index(t => t.disaggregatorId);
            
            CreateTable(
                "dbo.Aggregators",
                c => new
                    {
                        aggregatorId = c.Guid(nullable: false),
                        aggregatorDescription = c.String(nullable: false),
                        aggregatorStatus = c.Boolean(nullable: false),
                        defaultAggregator = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.aggregatorId);
            
            CreateTable(
                "dbo.Disaggregators",
                c => new
                    {
                        disaggregatorId = c.Guid(nullable: false),
                        disaggregatorDescription = c.String(nullable: false),
                        ActualValue = c.String(),
                        Aggregator_Id = c.Guid(),
                        DepartmentIndicatorValue_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.disaggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.Aggregator_Id)
                .ForeignKey("dbo.DepartmentIndicatorValues", t => t.DepartmentIndicatorValue_Id)
                .Index(t => t.Aggregator_Id)
                .Index(t => t.DepartmentIndicatorValue_Id);
            
            CreateTable(
                "dbo.AmrefOffices",
                c => new
                    {
                        amrefOfficeId = c.Guid(nullable: false),
                        amrefOfficeName = c.String(nullable: false),
                        amrefOfficeTypeId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        countryId = c.Guid(nullable: false),
                        amrefOfficeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.amrefOfficeId)
                .ForeignKey("dbo.AmrefOfficeTypes", t => t.amrefOfficeTypeId)
                .ForeignKey("dbo.Countries", t => t.countryId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.amrefOfficeTypeId)
                .Index(t => t.personId)
                .Index(t => t.countryId);
            
            CreateTable(
                "dbo.AmrefOfficeTypes",
                c => new
                    {
                        amrefOfficeTypeId = c.Guid(nullable: false),
                        AmrefOfficeTypeName = c.String(nullable: false),
                        officeTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.amrefOfficeTypeId);
            
            CreateTable(
                "dbo.Countries",
                c => new
                    {
                        countryId = c.Guid(nullable: false),
                        countryName = c.String(nullable: false),
                        countryCode = c.String(nullable: false),
                        countryStatusId = c.Guid(nullable: false),
                        countryActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.countryId)
                .ForeignKey("dbo.CountryStatus", t => t.countryStatusId)
                .Index(t => t.countryStatusId);
            
            CreateTable(
                "dbo.CountryStatus",
                c => new
                    {
                        countryStatusId = c.Guid(nullable: false),
                        countryStatusName = c.String(nullable: false),
                        statusActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.countryStatusId);
            
            CreateTable(
                "dbo.People",
                c => new
                    {
                        personId = c.Guid(nullable: false),
                        LastName = c.String(nullable: false, maxLength: 50),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        EmailAddress = c.String(nullable: false),
                        FullName = c.String(),
                    })
                .PrimaryKey(t => t.personId);
            
            CreateTable(
                "dbo.UserRoles",
                c => new
                    {
                        userRoleId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        ResourceItem = c.Int(nullable: false),
                        TargetObjectId = c.Guid(),
                    })
                .PrimaryKey(t => t.userRoleId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.AnnualActuals",
                c => new
                    {
                        annualActualId = c.Guid(nullable: false),
                        AnnualTargetId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        Indicatorvalue = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.annualActualId)
                .ForeignKey("dbo.AnnualTargets", t => t.AnnualTargetId)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId)
                .Index(t => t.AnnualTargetId)
                .Index(t => t.disaggregatorId);
            
            CreateTable(
                "dbo.AnnualTargets",
                c => new
                    {
                        annualTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                        FinancialYears_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.annualTargetId)
                .ForeignKey("dbo.FinancialYears", t => t.FinancialYears_Id)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId)
                .Index(t => t.projectIndicatorReportTemplateId)
                .Index(t => t.FinancialYears_Id);
            
            CreateTable(
                "dbo.FinancialYears",
                c => new
                    {
                        fincancialYearId = c.Guid(nullable: false),
                        financialYearName = c.String(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                        financialYearStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.fincancialYearId);
            
            CreateTable(
                "dbo.ProjectIndicatorReportTemplates",
                c => new
                    {
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        indicatorReportTemplateId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectIndicatorReportTemplateId)
                .ForeignKey("dbo.IndicatorReportTemplates", t => t.indicatorReportTemplateId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.indicatorReportTemplateId);
            
            CreateTable(
                "dbo.IndicatorReportTemplates",
                c => new
                    {
                        indicatorReportTemplateId = c.Guid(nullable: false),
                        indicatorReportTemplateName = c.String(nullable: false),
                        reportingFrequency = c.String(nullable: false),
                        status = c.Boolean(nullable: false),
                        global = c.Boolean(nullable: false),
                        published = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorReportTemplateId);
            
            CreateTable(
                "dbo.Projects",
                c => new
                    {
                        projectId = c.Guid(nullable: false),
                        projectShortTitle = c.String(nullable: false),
                        projectLongTitle = c.String(nullable: false),
                        projectStatusId = c.Guid(nullable: false),
                        projectRecepientTypeId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        managerEmail = c.String(),
                        currencyType = c.String(nullable: false),
                        totalBudget = c.Double(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                        costCentre = c.String(nullable: false),
                        projectDescription = c.String(nullable: false),
                        projectGoal = c.String(nullable: false),
                        projectState = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.ProjectRecepientTypes", t => t.projectRecepientTypeId)
                .ForeignKey("dbo.ProjectStatus", t => t.projectStatusId)
                .Index(t => t.projectStatusId)
                .Index(t => t.projectRecepientTypeId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ProjectAchievements",
                c => new
                    {
                        projectAchievementId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        achievementTitle = c.String(),
                        achievementDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectAchievementId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectActivities",
                c => new
                    {
                        projectActivityId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        activity = c.String(nullable: false),
                        expectedCompletionDate = c.DateTime(nullable: false),
                        percentageComplete = c.Int(nullable: false),
                        actualCompletionDate = c.DateTime(),
                        comments = c.String(),
                        done = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectActivityId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ProjectAnnualBudgets",
                c => new
                    {
                        projectAnnualBudgetId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        currencyType = c.String(),
                        amount = c.Single(nullable: false),
                        FinancialYears_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.projectAnnualBudgetId)
                .ForeignKey("dbo.FinancialYears", t => t.FinancialYears_Id)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.FinancialYears_Id);
            
            CreateTable(
                "dbo.ProjectAttributes",
                c => new
                    {
                        projectAttributeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        projectAttributeTypeId = c.Guid(nullable: false),
                        attributeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectAttributeId)
                .ForeignKey("dbo.ProjectAttributeTypes", t => t.projectAttributeTypeId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.projectAttributeTypeId);
            
            CreateTable(
                "dbo.ProjectAttributeTypes",
                c => new
                    {
                        projectAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                        attributeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectAttributeTypeId);
            
            CreateTable(
                "dbo.ProjectChallenges",
                c => new
                    {
                        projectChallengeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        challengeTitle = c.String(),
                        challengeDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectChallengeId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectCountries",
                c => new
                    {
                        projectCountryId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        countryId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectCountryId)
                .ForeignKey("dbo.Countries", t => t.countryId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.countryId);
            
            CreateTable(
                "dbo.ProjectDocuments",
                c => new
                    {
                        projectDocumentId = c.Guid(nullable: false),
                        projectDocumentName = c.String(nullable: false),
                        projectId = c.Guid(nullable: false),
                        author = c.String(nullable: false),
                        fileName = c.String(),
                        year = c.Int(nullable: false),
                        categoryId = c.Guid(nullable: false),
                        requireAuthorisation = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectDocumentId)
                .ForeignKey("dbo.Categories", t => t.categoryId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.categoryId);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        categoryId = c.Guid(nullable: false),
                        categoryName = c.String(),
                    })
                .PrimaryKey(t => t.categoryId);
            
            CreateTable(
                "dbo.ProjectDonors",
                c => new
                    {
                        projectDonorId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        donorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectDonorId)
                .ForeignKey("dbo.Donors", t => t.donorId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.donorId);
            
            CreateTable(
                "dbo.Donors",
                c => new
                    {
                        donorId = c.Guid(nullable: false),
                        donorName = c.String(nullable: false),
                        donorAbbrev = c.String(),
                        donorCategoryTypeId = c.Guid(nullable: false),
                        donorActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.donorId)
                .ForeignKey("dbo.DonorCategoryTypes", t => t.donorCategoryTypeId)
                .Index(t => t.donorCategoryTypeId);
            
            CreateTable(
                "dbo.DonorCategoryTypes",
                c => new
                    {
                        donorCategoryTypeId = c.Guid(nullable: false),
                        categoryName = c.String(nullable: false),
                        categoryStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.donorCategoryTypeId);
            
            CreateTable(
                "dbo.ProjectHeathSystemBlocks",
                c => new
                    {
                        projectHealthSystemBlockId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        healthSystemBlockId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectHealthSystemBlockId)
                .ForeignKey("dbo.HealthSystemBlocks", t => t.healthSystemBlockId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.healthSystemBlockId);
            
            CreateTable(
                "dbo.HealthSystemBlocks",
                c => new
                    {
                        healthSystemBlockId = c.Guid(nullable: false),
                        healthSystemBlockName = c.String(nullable: false),
                        healthSystemBlockStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.healthSystemBlockId);
            
            CreateTable(
                "dbo.ProjectImplementingOffices",
                c => new
                    {
                        projectImplementingOfficeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectImplementingOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.ProjectInnovations",
                c => new
                    {
                        projectInnovationId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        innovationTitle = c.String(),
                        innovationDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectInnovationId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectLessons",
                c => new
                    {
                        projectLessonId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        projectLessonName = c.String(),
                    })
                .PrimaryKey(t => t.projectLessonId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectLocations",
                c => new
                    {
                        projectLocationId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        locationId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectLocationId)
                .ForeignKey("dbo.Locations", t => t.locationId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.locationId);
            
            CreateTable(
                "dbo.Locations",
                c => new
                    {
                        locationId = c.Guid(nullable: false),
                        locationName = c.String(nullable: false),
                        countryId = c.Guid(nullable: false),
                        locationLevelId = c.Guid(nullable: false),
                        locationStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.locationId)
                .ForeignKey("dbo.Countries", t => t.countryId)
                .ForeignKey("dbo.LocationLevels", t => t.locationLevelId)
                .Index(t => t.countryId)
                .Index(t => t.locationLevelId);
            
            CreateTable(
                "dbo.LocationLevels",
                c => new
                    {
                        locationLevelId = c.Guid(nullable: false),
                        locationTypeId = c.Guid(nullable: false),
                        locationLevelName = c.String(nullable: false),
                        locationLevelActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.locationLevelId)
                .ForeignKey("dbo.LocationTypes", t => t.locationTypeId)
                .Index(t => t.locationTypeId);
            
            CreateTable(
                "dbo.LocationTypes",
                c => new
                    {
                        locationTypeId = c.Guid(nullable: false),
                        locationTypeName = c.String(nullable: false),
                        locationTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.locationTypeId);
            
            CreateTable(
                "dbo.ProjectMembers",
                c => new
                    {
                        projectMemberId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        projectRoleId = c.Guid(nullable: false),
                        photo = c.String(),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectMemberId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.ProjectRoles", t => t.projectRoleId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.personId)
                .Index(t => t.projectRoleId);
            
            CreateTable(
                "dbo.ProjectRoles",
                c => new
                    {
                        projectRoleId = c.Guid(nullable: false),
                        role = c.String(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectRoleId);
            
            CreateTable(
                "dbo.ProjectMilestones",
                c => new
                    {
                        projectMilestoneId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        milestoneName = c.String(nullable: false),
                        milestoneDescription = c.String(nullable: false),
                        projectMemberId = c.Guid(nullable: false),
                        expectedCompletionDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.projectMilestoneId)
                .ForeignKey("dbo.ProjectMembers", t => t.projectMemberId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.projectMemberId);
            
            CreateTable(
                "dbo.ProjectObjectives",
                c => new
                    {
                        projectObjectiveId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        projectObjectiveName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectObjectiveId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectOutcomes",
                c => new
                    {
                        projectOutcomeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        outcomeTitle = c.String(),
                        outcomeDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectOutcomeId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectOutputs",
                c => new
                    {
                        projectOutputId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        outputTitle = c.String(),
                        outputDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectOutputId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectPartners",
                c => new
                    {
                        projectPartnerId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        partnerName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectPartnerId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectRecepientTypes",
                c => new
                    {
                        projectRecepientTypeId = c.Guid(nullable: false),
                        recepientTypeName = c.String(nullable: false),
                        projectRecepientTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectRecepientTypeId);
            
            CreateTable(
                "dbo.ProjectResearchQuestions",
                c => new
                    {
                        projectResearchQuestionId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        researchQuestionTitle = c.String(),
                        researchQuestionDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectResearchQuestionId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectStatus",
                c => new
                    {
                        projectStatusId = c.Guid(nullable: false),
                        projectStatusName = c.String(nullable: false),
                        statusActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectStatusId);
            
            CreateTable(
                "dbo.ProjectStrategicDirections",
                c => new
                    {
                        projectStrategicDirectionId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        strategicDirectionId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectStrategicDirectionId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId)
                .Index(t => t.projectId)
                .Index(t => t.strategicDirectionId);
            
            CreateTable(
                "dbo.StrategicDirections",
                c => new
                    {
                        strategicDirectionId = c.Guid(nullable: false),
                        strategicDirectionName = c.String(nullable: false),
                        StrategicDirectionNumber = c.String(nullable: false),
                        strategicDirectionStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.strategicDirectionId);
            
            CreateTable(
                "dbo.ProjectSubRecepients",
                c => new
                    {
                        projectSubRecepientId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        subRecepientName = c.String(nullable: false),
                        budgetAllocation = c.Int(nullable: false),
                        status = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectSubRecepientId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProjectSupportOffices",
                c => new
                    {
                        projectSupportOfficeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectSupportOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.ApproveDepartmentUpdates",
                c => new
                    {
                        ApproveDeparmentUpdateId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        financialYearId = c.Guid(nullable: false),
                        month = c.String(nullable: false),
                        personId = c.Guid(nullable: false),
                        approvalDate = c.DateTime(nullable: false),
                        approved = c.Boolean(nullable: false),
                        rejected = c.Boolean(nullable: false),
                        comments = c.String(),
                    })
                .PrimaryKey(t => t.ApproveDeparmentUpdateId)
                .ForeignKey("dbo.FinancialYears", t => t.financialYearId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.financialYearId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.OfficeDepartments",
                c => new
                    {
                        officeDepartmentId = c.Guid(nullable: false),
                        departmentId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.officeDepartmentId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Departments", t => t.departmentId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.departmentId)
                .Index(t => t.amrefOfficeId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        departmentId = c.Guid(nullable: false),
                        DepartmentName = c.String(nullable: false),
                        personId = c.Guid(),
                    })
                .PrimaryKey(t => t.departmentId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ApproveProjectMonthlyActuals",
                c => new
                    {
                        approveProjectMonthlyActualid = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        financialYearId = c.Guid(nullable: false),
                        month = c.String(nullable: false),
                        comments = c.String(),
                        personId = c.Guid(nullable: false),
                        approved = c.Boolean(nullable: false),
                        confirm = c.Boolean(nullable: false),
                        approvalDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.approveProjectMonthlyActualid)
                .ForeignKey("dbo.FinancialYears", t => t.financialYearId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.financialYearId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.BusinessPlanFocusAreas",
                c => new
                    {
                        businessPlanFocusAreaId = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        FocusAreaName = c.String(nullable: false),
                        focusAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanFocusAreaId)
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId)
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId)
                .Index(t => t.businessPlanId)
                .Index(t => t.focusAreaId);
            
            CreateTable(
                "dbo.BusinessPlans",
                c => new
                    {
                        businessPlanId = c.Guid(nullable: false),
                        businessPlanName = c.String(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                        businessPlanStatusId = c.Guid(nullable: false),
                        closed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanId)
                .ForeignKey("dbo.BusinessPlanStatus", t => t.businessPlanStatusId)
                .Index(t => t.businessPlanStatusId);
            
            CreateTable(
                "dbo.BusinessPlanStatus",
                c => new
                    {
                        businessPlanstatusId = c.Guid(nullable: false),
                        statusName = c.String(nullable: false),
                        statusActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanstatusId);
            
            CreateTable(
                "dbo.FocusAreas",
                c => new
                    {
                        focusAreaId = c.Guid(nullable: false),
                        focusAreaName = c.String(nullable: false),
                        focusAreaStatus = c.Boolean(nullable: false),
                        focusAreaCode = c.String(nullable: false),
                        StrategicDirectionObjectiveId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.focusAreaId)
                .ForeignKey("dbo.StrategicDirectionObjectives", t => t.StrategicDirectionObjectiveId)
                .Index(t => t.StrategicDirectionObjectiveId);
            
            CreateTable(
                "dbo.StrategicDirectionObjectives",
                c => new
                    {
                        strategicDirectionObjectiveId = c.Guid(nullable: false),
                        businessPlanStrategicDirectionId = c.Guid(nullable: false),
                        strategicDirectionObjective = c.String(nullable: false),
                        objectiveCode = c.String(),
                    })
                .PrimaryKey(t => t.strategicDirectionObjectiveId)
                .ForeignKey("dbo.BusinessPlanStrategicDirections", t => t.businessPlanStrategicDirectionId)
                .Index(t => t.businessPlanStrategicDirectionId);
            
            CreateTable(
                "dbo.BusinessPlanStrategicDirections",
                c => new
                    {
                        businessPlanStrategicDirection = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        StrategicDirectionName = c.String(),
                        strategicDirectionId = c.Guid(nullable: false),
                        strategicDirectionCode = c.String(),
                    })
                .PrimaryKey(t => t.businessPlanStrategicDirection)
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId)
                .Index(t => t.businessPlanId)
                .Index(t => t.strategicDirectionId);
            
            CreateTable(
                "dbo.BusinessPlanHealthSystemBlocks",
                c => new
                    {
                        businessPlanHealthSystemBlockId = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        HealthSystemBlockName = c.String(nullable: false),
                        healthSystemBlockId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanHealthSystemBlockId)
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId)
                .ForeignKey("dbo.HealthSystemBlocks", t => t.healthSystemBlockId)
                .Index(t => t.businessPlanId)
                .Index(t => t.healthSystemBlockId);
            
            CreateTable(
                "dbo.BusinessPlanKeyInterventions",
                c => new
                    {
                        businessPlanKeyInterventionId = c.Guid(nullable: false),
                        businessPlanKeyResultId = c.Guid(nullable: false),
                        keyIntervention = c.String(nullable: false),
                        keyInterventionCode = c.String(),
                    })
                .PrimaryKey(t => t.businessPlanKeyInterventionId)
                .ForeignKey("dbo.BusinessPlanKeyResults", t => t.businessPlanKeyResultId)
                .Index(t => t.businessPlanKeyResultId);
            
            CreateTable(
                "dbo.BusinessPlanKeyResults",
                c => new
                    {
                        businessPlanKeyResultId = c.Guid(nullable: false),
                        strategicDirectionObjectiveId = c.Guid(nullable: false),
                        keyResult = c.String(nullable: false),
                        keyResultCode = c.String(),
                    })
                .PrimaryKey(t => t.businessPlanKeyResultId)
                .ForeignKey("dbo.StrategicDirectionObjectives", t => t.strategicDirectionObjectiveId)
                .Index(t => t.strategicDirectionObjectiveId);
            
            CreateTable(
                "dbo.BusinessPlanObjectives",
                c => new
                    {
                        businessPlanObjectiveId = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        ObjectiveName = c.String(nullable: false),
                        objectiveId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanObjectiveId)
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId)
                .ForeignKey("dbo.Objectives", t => t.objectiveId)
                .Index(t => t.businessPlanId)
                .Index(t => t.objectiveId);
            
            CreateTable(
                "dbo.Objectives",
                c => new
                    {
                        objectiveId = c.Guid(nullable: false),
                        objectiveCode = c.String(nullable: false),
                        objectiveName = c.String(nullable: false),
                        objectiveStatus = c.Boolean(nullable: false),
                        FocusAreaName = c.String(nullable: false),
                        focusAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.objectiveId)
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId)
                .Index(t => t.focusAreaId);
            
            CreateTable(
                "dbo.ContactTypes",
                c => new
                    {
                        contactTypeId = c.Guid(nullable: false),
                        contactTypeName = c.String(nullable: false),
                        contactActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.contactTypeId);
            
            CreateTable(
                "dbo.CountryAdmins",
                c => new
                    {
                        countryAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        approved = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.countryAdminId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.CourseAttributes",
                c => new
                    {
                        courseAttributeId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        courseAttributeTypeId = c.Guid(nullable: false),
                        attributeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseAttributeId)
                .ForeignKey("dbo.CourseAttributeTypes", t => t.courseAttributeTypeId)
                .ForeignKey("dbo.Courses", t => t.courseId)
                .Index(t => t.courseId)
                .Index(t => t.courseAttributeTypeId);
            
            CreateTable(
                "dbo.CourseAttributeTypes",
                c => new
                    {
                        courseAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseAttributeTypeId);
            
            CreateTable(
                "dbo.Courses",
                c => new
                    {
                        courseId = c.Guid(nullable: false),
                        courseName = c.String(nullable: false, maxLength: 50),
                        courseCode = c.String(nullable: false, maxLength: 50),
                        courseTypeId = c.Guid(nullable: false),
                        managingUnitId = c.Guid(nullable: false),
                        currencyType = c.String(nullable: false),
                        courseCost = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.courseId)
                .ForeignKey("dbo.CourseTypes", t => t.courseTypeId)
                .ForeignKey("dbo.ManagingUnits", t => t.managingUnitId)
                .Index(t => t.courseTypeId)
                .Index(t => t.managingUnitId);
            
            CreateTable(
                "dbo.CourseTypes",
                c => new
                    {
                        courseTypeId = c.Guid(nullable: false),
                        courseTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseTypeId);
            
            CreateTable(
                "dbo.ManagingUnits",
                c => new
                    {
                        managingUnitId = c.Guid(nullable: false),
                        managingUnitName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.managingUnitId);
            
            CreateTable(
                "dbo.CourseExams",
                c => new
                    {
                        courseExamId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        examId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.courseExamId)
                .ForeignKey("dbo.Courses", t => t.courseId)
                .ForeignKey("dbo.Exams", t => t.examId)
                .Index(t => t.courseId)
                .Index(t => t.examId);
            
            CreateTable(
                "dbo.Exams",
                c => new
                    {
                        examId = c.Guid(nullable: false),
                        examName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.examId);
            
            CreateTable(
                "dbo.CourseIntakePartnerApportionments",
                c => new
                    {
                        courseIntakePartnerApportionmentId = c.Guid(nullable: false),
                        courseIntakeId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                        amountPartner = c.Single(nullable: false),
                        amountAmref = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.courseIntakePartnerApportionmentId)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId)
                .ForeignKey("dbo.Partners", t => t.partnerId)
                .Index(t => t.courseIntakeId)
                .Index(t => t.partnerId);
            
            CreateTable(
                "dbo.CourseIntakes",
                c => new
                    {
                        courseIntakeId = c.Guid(nullable: false),
                        courseIntakeName = c.String(nullable: false),
                        courseId = c.Guid(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                        closed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.courseIntakeId)
                .ForeignKey("dbo.Courses", t => t.courseId)
                .Index(t => t.courseId);
            
            CreateTable(
                "dbo.Partners",
                c => new
                    {
                        partnerId = c.Guid(nullable: false),
                        partnerName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerId);
            
            CreateTable(
                "dbo.CoursePartners",
                c => new
                    {
                        coursePartnerId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.coursePartnerId)
                .ForeignKey("dbo.Courses", t => t.courseId)
                .ForeignKey("dbo.Partners", t => t.partnerId)
                .Index(t => t.courseId)
                .Index(t => t.partnerId);
            
            CreateTable(
                "dbo.CourseSubExams",
                c => new
                    {
                        courseSubExamId = c.Guid(nullable: false),
                        courseExamId = c.Guid(nullable: false),
                        subExamName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseSubExamId)
                .ForeignKey("dbo.CourseExams", t => t.courseExamId)
                .Index(t => t.courseExamId);
            
            CreateTable(
                "dbo.CourseUnitIntakes",
                c => new
                    {
                        courseUnitIntakeId = c.Guid(nullable: false),
                        unitId = c.Guid(nullable: false),
                        courseIntakeId = c.Guid(nullable: false),
                        courseUnitIntakeName = c.String(),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.courseUnitIntakeId)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId)
                .ForeignKey("dbo.Units", t => t.unitId)
                .Index(t => t.unitId)
                .Index(t => t.courseIntakeId);
            
            CreateTable(
                "dbo.Units",
                c => new
                    {
                        unitId = c.Guid(nullable: false),
                        unitName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.unitId);
            
            CreateTable(
                "dbo.CourseUnitRegistrations",
                c => new
                    {
                        courseUnitRegistrationId = c.Guid(nullable: false),
                        admissionNo = c.String(nullable: false),
                        courseIntakeId = c.Guid(nullable: false),
                        unitId = c.Guid(nullable: false),
                        unitComplete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.courseUnitRegistrationId)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId)
                .ForeignKey("dbo.Units", t => t.unitId)
                .Index(t => t.courseIntakeId)
                .Index(t => t.unitId);
            
            CreateTable(
                "dbo.CourseUnits",
                c => new
                    {
                        courseUnitId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        unitId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.courseUnitId)
                .ForeignKey("dbo.Courses", t => t.courseId)
                .ForeignKey("dbo.Units", t => t.unitId)
                .Index(t => t.courseId)
                .Index(t => t.unitId);
            
            CreateTable(
                "dbo.CourseUnitTypes",
                c => new
                    {
                        courseUnitTypeId = c.Guid(nullable: false),
                        courseUnitTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseUnitTypeId);
            
            CreateTable(
                "dbo.DataFrequencies",
                c => new
                    {
                        dataFrequencyId = c.Guid(nullable: false),
                        frequencyName = c.String(nullable: false),
                        durationNumber = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.dataFrequencyId);
            
            CreateTable(
                "dbo.DepartmentIndicatorValues",
                c => new
                    {
                        departmentIndicatorValueId = c.Guid(nullable: false),
                        departmentThemeIndicatorId = c.Guid(nullable: false),
                        financialYearId = c.Guid(nullable: false),
                        month = c.String(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        indicatorValue = c.String(),
                        approved = c.Boolean(nullable: false),
                        datePosted = c.DateTime(nullable: false),
                        ActualValue = c.String(),
                        indicatorId = c.Guid(nullable: false),
                        DisaggregatorValue = c.String(),
                        OfficeDepartmentId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.departmentIndicatorValueId)
                .ForeignKey("dbo.FinancialYears", t => t.financialYearId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.DepartmentThemeIndicators", t => t.departmentThemeIndicatorId)
                .ForeignKey("dbo.OfficeDepartments", t => t.OfficeDepartmentId)
                .Index(t => t.departmentThemeIndicatorId)
                .Index(t => t.financialYearId)
                .Index(t => t.indicatorId)
                .Index(t => t.OfficeDepartmentId);
            
            CreateTable(
                "dbo.Indicators",
                c => new
                    {
                        indicatorId = c.Guid(nullable: false),
                        indicatorName = c.String(nullable: false),
                        indicatorDescription = c.String(nullable: false),
                        indicatorStatusId = c.Guid(nullable: false),
                        globalUse = c.Boolean(nullable: false),
                        MonthlyTarget_monthlyTargetId = c.Guid(),
                        OfficeIndicatorSubIndicator_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.indicatorId)
                .ForeignKey("dbo.IndicatorStatus", t => t.indicatorStatusId)
                .ForeignKey("dbo.MonthlyTargets", t => t.MonthlyTarget_monthlyTargetId)
                .ForeignKey("dbo.OfficeIndicatorSubIndicators", t => t.OfficeIndicatorSubIndicator_Id)
                .Index(t => t.indicatorStatusId)
                .Index(t => t.MonthlyTarget_monthlyTargetId)
                .Index(t => t.OfficeIndicatorSubIndicator_Id);
            
            CreateTable(
                "dbo.IndicatorStatus",
                c => new
                    {
                        indicatorStatusId = c.Guid(nullable: false),
                        indicatorStatusName = c.String(nullable: false),
                        indicatorStatusActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorStatusId);
            
            CreateTable(
                "dbo.DepartmentThemeIndicators",
                c => new
                    {
                        departmentThemeIndicatorId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        themeId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.departmentThemeIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .ForeignKey("dbo.Themes", t => t.themeId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.themeId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.Themes",
                c => new
                    {
                        themeId = c.Guid(nullable: false),
                        themeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.themeId);
            
            CreateTable(
                "dbo.EvaluationResults",
                c => new
                    {
                        evaluationResultId = c.Guid(nullable: false),
                        projectEvaluationId = c.Guid(nullable: false),
                        resultSummary = c.String(nullable: false),
                        evaluationReport = c.String(),
                    })
                .PrimaryKey(t => t.evaluationResultId)
                .ForeignKey("dbo.ProjectEvaluations", t => t.projectEvaluationId)
                .Index(t => t.projectEvaluationId);
            
            CreateTable(
                "dbo.ProjectEvaluations",
                c => new
                    {
                        projectEvaluationId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        EvaluationTitle = c.String(nullable: false),
                        EvaluationDescription = c.String(nullable: false),
                        evaluationTypeId = c.Guid(nullable: false),
                        evaluationStartDate = c.DateTime(nullable: false),
                        evaluationEndDate = c.DateTime(nullable: false),
                        accomplished = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectEvaluationId)
                .ForeignKey("dbo.EvaluationTypes", t => t.evaluationTypeId)
                .Index(t => t.evaluationTypeId);
            
            CreateTable(
                "dbo.EvaluationTypes",
                c => new
                    {
                        evaluationTypeId = c.Guid(nullable: false),
                        evaluationTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.evaluationTypeId);
            
            CreateTable(
                "dbo.ExamSeries",
                c => new
                    {
                        examSeriesId = c.Guid(nullable: false),
                        examId = c.Guid(nullable: false),
                        seriesName = c.String(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.examSeriesId)
                .ForeignKey("dbo.Exams", t => t.examId)
                .Index(t => t.examId);
            
            CreateTable(
                "dbo.FeeItems",
                c => new
                    {
                        courseFeeId = c.Guid(nullable: false),
                        itemName = c.String(nullable: false),
                        courseUnitId = c.Guid(nullable: false),
                        amount = c.Single(nullable: false),
                        amrefApportionment = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.courseFeeId)
                .ForeignKey("dbo.CourseUnits", t => t.courseUnitId)
                .Index(t => t.courseUnitId);
            
            CreateTable(
                "dbo.FocusAreaIndicators",
                c => new
                    {
                        focusAreaindicatorId = c.Guid(nullable: false),
                        focusAreaId = c.Guid(nullable: false),
                        indicatorCode = c.String(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.focusAreaindicatorId)
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.focusAreaId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.FrActions",
                c => new
                    {
                        actionId = c.Guid(nullable: false),
                        actionDescription = c.String(nullable: false),
                        dateDue = c.DateTime(nullable: false),
                        friendOfAmrefId = c.Guid(nullable: false),
                        outcomeInCash = c.Boolean(nullable: false),
                        outcomeInKind = c.Boolean(nullable: false),
                        remarks = c.String(nullable: false),
                        actionDone = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.actionId)
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId)
                .Index(t => t.friendOfAmrefId);
            
            CreateTable(
                "dbo.FriendOfAmrefs",
                c => new
                    {
                        friendOfAmrefId = c.Guid(nullable: false),
                        friendOfAmrefName = c.String(nullable: false),
                        friendOfAmrefTypeId = c.Guid(nullable: false),
                        CountryName = c.String(nullable: false),
                        countryId = c.Guid(nullable: false),
                        PersonName = c.String(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.friendOfAmrefId)
                .ForeignKey("dbo.Countries", t => t.countryId)
                .ForeignKey("dbo.FriendOfAmrefTypes", t => t.friendOfAmrefTypeId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.friendOfAmrefTypeId)
                .Index(t => t.countryId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.FriendOfAmrefTypes",
                c => new
                    {
                        friendOfAmrefTypeId = c.Guid(nullable: false),
                        friendOfAmrefTypeName = c.String(nullable: false),
                        friendTypeActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.friendOfAmrefTypeId);
            
            CreateTable(
                "dbo.FriendOfAmrefContacts",
                c => new
                    {
                        friendOfAmrefContactId = c.Guid(nullable: false),
                        friendOfAmrefId = c.Guid(nullable: false),
                        contactTypeId = c.Guid(nullable: false),
                        friendOfAmrefAddress = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.friendOfAmrefContactId)
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId)
                .Index(t => t.friendOfAmrefId);
            
            CreateTable(
                "dbo.FriendOfAmrefExternalContacts",
                c => new
                    {
                        friendOfAmrefExternalContactId = c.Guid(nullable: false),
                        friendOfAmrefId = c.Guid(nullable: false),
                        externalContactName = c.String(),
                        externalContactAddress = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.friendOfAmrefExternalContactId)
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId)
                .Index(t => t.friendOfAmrefId);
            
            CreateTable(
                "dbo.FriendOfAmrefOrganisationContactPersons",
                c => new
                    {
                        friendOfAmrefOrganisationContactPersonId = c.Guid(nullable: false),
                        organisationId = c.Guid(nullable: false),
                        FriendOfAmrefName = c.String(nullable: false),
                        friendOfAmrefId = c.Guid(nullable: false),
                        PersonName = c.String(nullable: false),
                        personId = c.Guid(nullable: false),
                        contactActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.friendOfAmrefOrganisationContactPersonId)
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId)
                .ForeignKey("dbo.Organisations", t => t.organisationId)
                .Index(t => t.organisationId)
                .Index(t => t.friendOfAmrefId);
            
            CreateTable(
                "dbo.Organisations",
                c => new
                    {
                        organisationId = c.Guid(nullable: false),
                        organisationName = c.String(nullable: false),
                        organisationActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.organisationId);
            
            CreateTable(
                "dbo.HealthSystemBlockIndicators",
                c => new
                    {
                        healthSystemBlockIndicatorId = c.Guid(nullable: false),
                        healthSystemBlockId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        indicatorTypeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.healthSystemBlockIndicatorId)
                .ForeignKey("dbo.HealthSystemBlocks", t => t.healthSystemBlockId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId)
                .Index(t => t.healthSystemBlockId)
                .Index(t => t.indicatorId)
                .Index(t => t.indicatorTypeId);
            
            CreateTable(
                "dbo.IndicatorTypes",
                c => new
                    {
                        indicatorTypeId = c.Guid(nullable: false),
                        indicatorTypeName = c.String(nullable: false),
                        indicatorTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorTypeId);
            
            CreateTable(
                "dbo.HQAdmins",
                c => new
                    {
                        hQAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.hQAdminId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.IndicatorAggregators",
                c => new
                    {
                        indicatorAggregatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorAggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.indicatorId)
                .Index(t => t.aggregatorId);
            
            CreateTable(
                "dbo.IndicatorAlias",
                c => new
                    {
                        indicatorAliasId = c.Guid(nullable: false),
                        indicatorName = c.String(nullable: false),
                        indicatorDescription = c.String(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorAliasId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.IndicatorDisaggregators",
                c => new
                    {
                        indicatorDisaggregatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorDisaggregatorId)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.indicatorId)
                .Index(t => t.disaggregatorId);
            
            CreateTable(
                "dbo.IndicatorManagers",
                c => new
                    {
                        indicatorManagerId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorManagerId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.IndicatorMeasureTypes",
                c => new
                    {
                        indicatorMeasureTypeId = c.Guid(nullable: false),
                        measureType = c.String(),
                    })
                .PrimaryKey(t => t.indicatorMeasureTypeId);
            
            CreateTable(
                "dbo.IndicatorReferences",
                c => new
                    {
                        indicatorReferenceId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        agencyId = c.Guid(nullable: false),
                        AgencyDocument = c.String(nullable: false),
                        agencyDocumentUrl = c.String(),
                        pageNumber = c.String(nullable: false),
                        DateLastAccessed = c.DateTime(nullable: false),
                        documentStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorReferenceId)
                .ForeignKey("dbo.Agencies", t => t.agencyId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.indicatorId)
                .Index(t => t.agencyId);
            
            CreateTable(
                "dbo.IndicatorSubIndicators",
                c => new
                    {
                        indicatorSubIndicatorId = c.Guid(nullable: false),
                        primaryIndicatorId = c.Guid(nullable: false),
                        subIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorSubIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.primaryIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.subIndicatorId)
                .Index(t => t.primaryIndicatorId)
                .Index(t => t.subIndicatorId);
            
            CreateTable(
                "dbo.IndicatorTargets",
                c => new
                    {
                        indicatorTargetId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        indicator = c.String(nullable: false),
                        financialYearId = c.String(nullable: false),
                        quarter = c.Int(nullable: false),
                        men = c.Single(nullable: false),
                        women = c.Single(nullable: false),
                        boys = c.Single(nullable: false),
                        girls = c.Single(nullable: false),
                        other = c.Single(nullable: false),
                        typeOfMeasure = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorTargetId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.IndicatorValues",
                c => new
                    {
                        indicatorValueId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        indicator = c.String(nullable: false),
                        financialYearId = c.String(nullable: false),
                        quarter = c.Int(nullable: false),
                        men = c.Single(nullable: false),
                        women = c.Single(nullable: false),
                        boys = c.Single(nullable: false),
                        girls = c.Single(nullable: false),
                        other = c.Single(nullable: false),
                        typeOfMeasure = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorValueId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.KeyInterventionAreas",
                c => new
                    {
                        keyInterventionAreaId = c.Guid(nullable: false),
                        focusAreaId = c.Guid(nullable: false),
                        keyInterventionCode = c.String(),
                        keyInterventionAreaName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.keyInterventionAreaId)
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId)
                .Index(t => t.focusAreaId);
            
            CreateTable(
                "dbo.ManagementUnitAdmins",
                c => new
                    {
                        managementUnitAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        managingUnitId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.managementUnitAdminId)
                .ForeignKey("dbo.ManagingUnits", t => t.managingUnitId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId)
                .Index(t => t.managingUnitId);
            
            CreateTable(
                "dbo.MessageTypes",
                c => new
                    {
                        messageTypeId = c.Guid(nullable: false),
                        messageTypeName = c.String(nullable: false),
                        escalationDays = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.messageTypeId);
            
            CreateTable(
                "dbo.MonthlyActuals",
                c => new
                    {
                        monthlyActualId = c.Guid(nullable: false),
                        financialYearId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                        indicatorDisaggregatorId = c.Guid(nullable: false),
                        month = c.String(nullable: false),
                        Indicatorvalue = c.Int(),
                    })
                .PrimaryKey(t => t.monthlyActualId)
                .ForeignKey("dbo.FinancialYears", t => t.financialYearId)
                .ForeignKey("dbo.IndicatorDisaggregators", t => t.indicatorDisaggregatorId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.financialYearId)
                .Index(t => t.projectId)
                .Index(t => t.indicatorDisaggregatorId);
            
            CreateTable(
                "dbo.MonthlyTargets",
                c => new
                    {
                        monthlyTargetId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        October = c.Int(),
                        November = c.Int(),
                        December = c.Int(),
                        January = c.Int(),
                        February = c.Int(),
                        March = c.Int(),
                        April = c.Int(),
                        May = c.Int(),
                        June = c.Int(),
                        July = c.Int(),
                        August = c.Int(),
                        September = c.Int(),
                        targetClosed = c.Boolean(nullable: false),
                        FinancialYears_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.monthlyTargetId)
                .ForeignKey("dbo.FinancialYears", t => t.FinancialYears_Id)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.FinancialYears_Id);
            
            CreateTable(
                "dbo.OfficeIndicatorSubIndicators",
                c => new
                    {
                        officeIndicatorSubIndicatorId = c.Guid(nullable: false),
                        officeMonitoringIndicatorId = c.Guid(nullable: false),
                        subIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.officeIndicatorSubIndicatorId)
                .ForeignKey("dbo.OfficeMonitoringIndicators", t => t.officeMonitoringIndicatorId)
                .Index(t => t.officeMonitoringIndicatorId);
            
            CreateTable(
                "dbo.OfficeMonitoringIndicators",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.amrefOfficeId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.OfficeInterventionAreas",
                c => new
                    {
                        officeInterventionAreaId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.officeInterventionAreaId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .Index(t => t.amrefOfficeId)
                .Index(t => t.keyInterventionAreaId);
            
            CreateTable(
                "dbo.OfficeProgramIndicators",
                c => new
                    {
                        officeProgramIndicatorId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(),
                        keyInterventionCode = c.String(),
                    })
                .PrimaryKey(t => t.officeProgramIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.indicatorId)
                .Index(t => t.keyInterventionAreaId);
            
            CreateTable(
                "dbo.OfficePrograms",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                        programmeId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        status = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Programmes", t => t.programmeId)
                .Index(t => t.amrefOfficeId)
                .Index(t => t.programmeId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.Programmes",
                c => new
                    {
                        programmeId = c.Guid(nullable: false),
                        programme = c.String(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.programmeId);
            
            CreateTable(
                "dbo.OrganisationActivities",
                c => new
                    {
                        organisationActivityId = c.Guid(nullable: false),
                        organisationId = c.Guid(nullable: false),
                        PersonName = c.String(nullable: false),
                        FriendOfAmrefName = c.String(nullable: false),
                        friendOfAmrefId = c.Guid(nullable: false),
                        activitySummary = c.String(nullable: false),
                        dateOfActivity = c.DateTime(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.organisationActivityId)
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId)
                .ForeignKey("dbo.Organisations", t => t.organisationId)
                .Index(t => t.organisationId)
                .Index(t => t.friendOfAmrefId);
            
            CreateTable(
                "dbo.OrganisationContacts",
                c => new
                    {
                        organisationContactId = c.Guid(nullable: false),
                        organisationId = c.Guid(nullable: false),
                        contactTypeId = c.Guid(nullable: false),
                        contact = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.organisationContactId)
                .ForeignKey("dbo.Organisations", t => t.organisationId)
                .Index(t => t.organisationId);
            
            CreateTable(
                "dbo.PartnerApportionments",
                c => new
                    {
                        partnerApportionmentId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                        apportionmentPercentage = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.partnerApportionmentId)
                .ForeignKey("dbo.Partners", t => t.partnerId)
                .Index(t => t.partnerId);
            
            CreateTable(
                "dbo.PartnerAttributes",
                c => new
                    {
                        partnerAttributeId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                        partnerAttributeTypeId = c.Guid(nullable: false),
                        attributeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerAttributeId)
                .ForeignKey("dbo.PartnerAttributeTypes", t => t.partnerAttributeTypeId)
                .ForeignKey("dbo.Partners", t => t.partnerId)
                .Index(t => t.partnerId)
                .Index(t => t.partnerAttributeTypeId);
            
            CreateTable(
                "dbo.PartnerAttributeTypes",
                c => new
                    {
                        partnerAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerAttributeTypeId);
            
            CreateTable(
                "dbo.PartnerContacts",
                c => new
                    {
                        partnerContactId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                        contactTypeId = c.Guid(nullable: false),
                        partnerContactValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerContactId)
                .ForeignKey("dbo.ContactTypes", t => t.contactTypeId)
                .ForeignKey("dbo.Partners", t => t.partnerId)
                .Index(t => t.partnerId)
                .Index(t => t.contactTypeId);
            
            CreateTable(
                "dbo.PartnerContactTypes",
                c => new
                    {
                        partnerContactTypeId = c.Guid(nullable: false),
                        partnerContactTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerContactTypeId);
            
            CreateTable(
                "dbo.PersonNotifications",
                c => new
                    {
                        personNotificationId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        message = c.String(nullable: false),
                        messageTypeId = c.Guid(nullable: false),
                        actionDate = c.DateTime(nullable: false),
                        escalated = c.Boolean(nullable: false),
                        closed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.personNotificationId)
                .ForeignKey("dbo.MessageTypes", t => t.messageTypeId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId)
                .Index(t => t.messageTypeId);
            
            CreateTable(
                "dbo.ProgramIndicatorSubIndicators",
                c => new
                    {
                        programIndicatorSubIndicatorId = c.Guid(nullable: false),
                        programMonitoringIndicatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programIndicatorSubIndicatorId)
                .ForeignKey("dbo.ProgramMonitoringIndicators", t => t.programMonitoringIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .Index(t => t.programMonitoringIndicatorId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.ProgramMonitoringIndicators",
                c => new
                    {
                        programMonitoringIndicatorId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.programMonitoringIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.ProgramInterventionAreas",
                c => new
                    {
                        programInterventionAreaId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programInterventionAreaId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .Index(t => t.officeProgramId)
                .Index(t => t.keyInterventionAreaId);
            
            CreateTable(
                "dbo.ProgramProjects",
                c => new
                    {
                        programProjectId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programProjectId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.officeProgramId);
            
            CreateTable(
                "dbo.ProgramProposals",
                c => new
                    {
                        programProposalId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        officeProgramId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.programProposalId)
                .ForeignKey("dbo.OfficePrograms", t => t.officeProgramId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.officeProgramId);
            
            CreateTable(
                "dbo.Proposals",
                c => new
                    {
                        proposalId = c.Guid(nullable: false),
                        proposalShortTitle = c.String(nullable: false),
                        proposalLongTitle = c.String(nullable: false),
                        projectDuration = c.Int(nullable: false),
                        proposedBudget = c.Double(nullable: false),
                        currencyType = c.String(),
                        proposalGoal = c.String(nullable: false),
                        proposalStatusId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        received = c.Boolean(nullable: false),
                        dateReceived = c.DateTime(),
                        receivedBy = c.Guid(),
                        closed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalId)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.ProposalStatus", t => t.proposalStatusId)
                .ForeignKey("dbo.People", t => t.receivedBy)
                .Index(t => t.proposalStatusId)
                .Index(t => t.personId)
                .Index(t => t.fincancialYearId)
                .Index(t => t.receivedBy);
            
            CreateTable(
                "dbo.ProposalStatus",
                c => new
                    {
                        proposalStatusId = c.Guid(nullable: false),
                        proposalStatusName = c.String(nullable: false),
                        statusActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalStatusId);
            
            CreateTable(
                "dbo.ProjectCoRecepients",
                c => new
                    {
                        projectCoRecepientId = c.Guid(nullable: false),
                        projectCoRecepientName = c.String(nullable: false),
                        projectRecepientTypeId = c.Guid(nullable: false),
                        AmountReceived = c.Double(nullable: false),
                        Currency = c.String(nullable: false),
                        ProjectId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectCoRecepientId)
                .ForeignKey("dbo.Projects", t => t.ProjectId)
                .ForeignKey("dbo.ProjectRecepientTypes", t => t.projectRecepientTypeId)
                .Index(t => t.projectRecepientTypeId)
                .Index(t => t.ProjectId);
            
            CreateTable(
                "dbo.ProjectIndicatorAggregators",
                c => new
                    {
                        projectIndicatorAggregatorId = c.Guid(nullable: false),
                        projectIndicatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectIndicatorAggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId)
                .ForeignKey("dbo.ProjectIndicators", t => t.projectIndicatorId)
                .Index(t => t.projectIndicatorId)
                .Index(t => t.aggregatorId);
            
            CreateTable(
                "dbo.ProjectIndicators",
                c => new
                    {
                        projectIndicatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        indicatorTypeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(),
                        disaggregator1 = c.Guid(),
                        disaggregator2 = c.Guid(),
                        cumulative = c.Boolean(nullable: false),
                        reducing = c.Boolean(nullable: false),
                        firstDisaggregator_Id = c.Guid(),
                        secondDisaggregator_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.projectIndicatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId)
                .ForeignKey("dbo.Disaggregators", t => t.firstDisaggregator_Id)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .ForeignKey("dbo.Disaggregators", t => t.secondDisaggregator_Id)
                .Index(t => t.indicatorId)
                .Index(t => t.indicatorTypeId)
                .Index(t => t.projectId)
                .Index(t => t.aggregatorId)
                .Index(t => t.firstDisaggregator_Id)
                .Index(t => t.secondDisaggregator_Id);
            
            CreateTable(
                "dbo.ProjectIndicatorSubIndicators",
                c => new
                    {
                        projectIndicatorSubIndicatorId = c.Guid(nullable: false),
                        projectIndicatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectIndicatorSubIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.ProjectIndicators", t => t.projectIndicatorId)
                .Index(t => t.projectIndicatorId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.ProjectIndicatorValues",
                c => new
                    {
                        projectIndicatorValueId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        FinancialYearName = c.String(),
                        dateReported = c.DateTime(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        disaggregator1 = c.Guid(),
                        disaggregator2 = c.Guid(),
                        month = c.String(nullable: false),
                        ActualValue = c.String(),
                        confirmed = c.Boolean(nullable: false),
                        approved = c.Boolean(nullable: false),
                        comments = c.String(),
                        DisaggregatorValue = c.String(),
                    })
                .PrimaryKey(t => t.projectIndicatorValueId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.DisaggregatorSets",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ActualValue = c.String(),
                        disaggregator1_Id = c.Guid(),
                        disaggregator2_Id = c.Guid(),
                        ProjectIndicatorValue_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregator1_Id)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregator2_Id)
                .ForeignKey("dbo.ProjectIndicatorValues", t => t.ProjectIndicatorValue_Id)
                .Index(t => t.disaggregator1_Id)
                .Index(t => t.disaggregator2_Id)
                .Index(t => t.ProjectIndicatorValue_Id);
            
            CreateTable(
                "dbo.ProjectInterventionAreas",
                c => new
                    {
                        projectInterventionAreaId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        keyInterventionAreaId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectInterventionAreaId)
                .ForeignKey("dbo.KeyInterventionAreas", t => t.keyInterventionAreaId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.keyInterventionAreaId);
            
            CreateTable(
                "dbo.ProjectStrategicObjectives",
                c => new
                    {
                        projectStrategicObjectiveId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        strategicDirectionObjectiveId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectStrategicObjectiveId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .ForeignKey("dbo.StrategicDirectionObjectives", t => t.strategicDirectionObjectiveId)
                .Index(t => t.projectId)
                .Index(t => t.strategicDirectionObjectiveId);
            
            CreateTable(
                "dbo.ProjectUserGroups",
                c => new
                    {
                        projectUserGroupId = c.Guid(nullable: false),
                        emailAddress = c.String(nullable: false),
                        projectId = c.Guid(nullable: false),
                        groupRoleId = c.Guid(nullable: false),
                        approved = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectUserGroupId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId);
            
            CreateTable(
                "dbo.ProposalAssistantReviewers",
                c => new
                    {
                        proposalAssistantRevieweeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalAssistantRevieweeId)
                .ForeignKey("dbo.People", t => t.personId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ProposalCorecepients",
                c => new
                    {
                        proposalCorecepientId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        corecepientName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.proposalCorecepientId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId);
            
            CreateTable(
                "dbo.ProposalDonors",
                c => new
                    {
                        proposalDonorId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        donorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalDonorId)
                .ForeignKey("dbo.Donors", t => t.donorId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.donorId);
            
            CreateTable(
                "dbo.ProposalFeedbacks",
                c => new
                    {
                        proposalFeedbackId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        proposalFeedbackName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.proposalFeedbackId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId);
            
            CreateTable(
                "dbo.ProposalImplementingOffices",
                c => new
                    {
                        proposalImplementingOfficeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalImplementingOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.ProposalLocations",
                c => new
                    {
                        proposalLocationId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        locationId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalLocationId)
                .ForeignKey("dbo.Locations", t => t.locationId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.locationId);
            
            CreateTable(
                "dbo.ProposalManagers",
                c => new
                    {
                        proposalManagerId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalManagerId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ProposalObjectives",
                c => new
                    {
                        proposalObjectiveId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        objective = c.String(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalObjectiveId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId);
            
            CreateTable(
                "dbo.ProposalReviewerComments",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        proposalReviewerId = c.Guid(nullable: false),
                        dateCommented = c.DateTime(nullable: false),
                        comment = c.String(),
                        personId = c.Guid(nullable: false),
                        signedOff = c.Boolean(nullable: false),
                        submittedToDonor = c.Boolean(nullable: false),
                        dateSubmittedToDonor = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProposalReviewers", t => t.proposalReviewerId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.proposalReviewerId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ProposalReviewers",
                c => new
                    {
                        proposalReviewerId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        reviewerId = c.Guid(nullable: false),
                        readerId = c.Guid(nullable: false),
                        assigner = c.Guid(nullable: false),
                        dateAssigned = c.DateTime(nullable: false),
                        comments = c.String(),
                    })
                .PrimaryKey(t => t.proposalReviewerId)
                .ForeignKey("dbo.People", t => t.assigner)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .ForeignKey("dbo.People", t => t.readerId)
                .ForeignKey("dbo.People", t => t.reviewerId)
                .Index(t => t.proposalId)
                .Index(t => t.reviewerId)
                .Index(t => t.readerId)
                .Index(t => t.assigner);
            
            CreateTable(
                "dbo.ProposalStrategicDirections",
                c => new
                    {
                        proposalStrategicDirectionId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        strategicDirectionId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalStrategicDirectionId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId)
                .Index(t => t.proposalId)
                .Index(t => t.strategicDirectionId);
            
            CreateTable(
                "dbo.ProposalSubmissions",
                c => new
                    {
                        proposalSubmissionId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        submissionDate = c.DateTime(nullable: false),
                        docfilename = c.String(),
                        documentVersion = c.String(nullable: false),
                        proposalSubmissionTypeId = c.Guid(nullable: false),
                        reviewerSubmission = c.Boolean(nullable: false),
                        comments = c.String(),
                        personId = c.Guid(),
                    })
                .PrimaryKey(t => t.proposalSubmissionId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .ForeignKey("dbo.ProposalSubmissionTypes", t => t.proposalSubmissionTypeId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.proposalId)
                .Index(t => t.proposalSubmissionTypeId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.ProposalSubmissionTypes",
                c => new
                    {
                        proposalSubmissionTypeId = c.Guid(nullable: false),
                        submissionTypeName = c.String(nullable: false),
                        submissionTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalSubmissionTypeId);
            
            CreateTable(
                "dbo.ProposalSubmittingOffices",
                c => new
                    {
                        proposalSubmittingOfficeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalSubmittingOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.ProposalSupportOffices",
                c => new
                    {
                        proposalSupportOfficeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalSupportOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId)
                .Index(t => t.amrefOfficeId);
            
            CreateTable(
                "dbo.ProposalUserGroups",
                c => new
                    {
                        proposalUserGroupId = c.Guid(nullable: false),
                        emailAddress = c.String(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        groupRoleId = c.Guid(nullable: false),
                        approved = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalUserGroupId)
                .ForeignKey("dbo.Proposals", t => t.proposalId)
                .Index(t => t.proposalId);
            
            CreateTable(
                "dbo.QuarterlyActuals",
                c => new
                    {
                        quarterlyActualId = c.Guid(nullable: false),
                        quarterlyTargetId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        Indicatorvalue = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.quarterlyActualId)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId)
                .ForeignKey("dbo.QuarterlyTargets", t => t.quarterlyTargetId)
                .Index(t => t.quarterlyTargetId)
                .Index(t => t.disaggregatorId);
            
            CreateTable(
                "dbo.QuarterlyTargets",
                c => new
                    {
                        quarterlyTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        quarter = c.Int(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                        FinancialYears_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.quarterlyTargetId)
                .ForeignKey("dbo.FinancialYears", t => t.FinancialYears_Id)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId)
                .Index(t => t.projectIndicatorReportTemplateId)
                .Index(t => t.FinancialYears_Id);
            
            CreateTable(
                "dbo.ReportTemplateIndicatorAggregators",
                c => new
                    {
                        reportTemplateIndicatorAggregatorId = c.Guid(nullable: false),
                        ReportTemplateIndicatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.reportTemplateIndicatorAggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId)
                .Index(t => t.aggregatorId);
            
            CreateTable(
                "dbo.ReportTemplateIndicators",
                c => new
                    {
                        reportTemplateIndicatorId = c.Guid(nullable: false),
                        indicatorReportTemplateId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        indicatorTypeId = c.Guid(nullable: false),
                        cumulative = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.reportTemplateIndicatorId)
                .ForeignKey("dbo.IndicatorReportTemplates", t => t.indicatorReportTemplateId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId)
                .Index(t => t.indicatorReportTemplateId)
                .Index(t => t.indicatorId)
                .Index(t => t.indicatorTypeId);
            
            CreateTable(
                "dbo.SemiAnnualActuals",
                c => new
                    {
                        semiAnnualActualId = c.Guid(nullable: false),
                        semiAnnualTargetId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        Indicatorvalue = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.semiAnnualActualId)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId)
                .ForeignKey("dbo.SemiAnnualTargets", t => t.semiAnnualTargetId)
                .Index(t => t.semiAnnualTargetId)
                .Index(t => t.disaggregatorId);
            
            CreateTable(
                "dbo.SemiAnnualTargets",
                c => new
                    {
                        semiAnnualTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        half = c.Int(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                        FinancialYears_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.semiAnnualTargetId)
                .ForeignKey("dbo.FinancialYears", t => t.FinancialYears_Id)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId)
                .Index(t => t.projectIndicatorReportTemplateId)
                .Index(t => t.FinancialYears_Id);
            
            CreateTable(
                "dbo.Simulators",
                c => new
                    {
                        simulatorId = c.Guid(nullable: false),
                        adminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        status = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.simulatorId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.SponsorAddresses",
                c => new
                    {
                        sponsorAddressId = c.Guid(nullable: false),
                        sponsorId = c.Guid(nullable: false),
                        contactTypeId = c.Guid(nullable: false),
                        sponsorAddressName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorAddressId)
                .ForeignKey("dbo.ContactTypes", t => t.contactTypeId)
                .ForeignKey("dbo.Sponsors", t => t.sponsorId)
                .Index(t => t.sponsorId)
                .Index(t => t.contactTypeId);
            
            CreateTable(
                "dbo.Sponsors",
                c => new
                    {
                        sponsorId = c.Guid(nullable: false),
                        sponsorName = c.String(nullable: false),
                        contactPerson = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorId);
            
            CreateTable(
                "dbo.SponsorAddressTypes",
                c => new
                    {
                        sponsorAddressTypeId = c.Guid(nullable: false),
                        addressTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorAddressTypeId);
            
            CreateTable(
                "dbo.SponsorAttributes",
                c => new
                    {
                        sponsorAttributeId = c.Guid(nullable: false),
                        sponsorId = c.Guid(nullable: false),
                        sponsorAttributeTypeId = c.Guid(nullable: false),
                        attributeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorAttributeId)
                .ForeignKey("dbo.SponsorAttributeTypes", t => t.sponsorAttributeTypeId)
                .ForeignKey("dbo.Sponsors", t => t.sponsorId)
                .Index(t => t.sponsorId)
                .Index(t => t.sponsorAttributeTypeId);
            
            CreateTable(
                "dbo.SponsorAttributeTypes",
                c => new
                    {
                        sponsorAttributeTypeId = c.Guid(nullable: false),
                        attributeTyepeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorAttributeTypeId);
            
            CreateTable(
                "dbo.StrategicDirectionIndicators",
                c => new
                    {
                        strategicDirectionIndicatorId = c.Guid(nullable: false),
                        strategicDirectionId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        indicatorTypeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.strategicDirectionIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId)
                .Index(t => t.strategicDirectionId)
                .Index(t => t.indicatorId)
                .Index(t => t.indicatorTypeId);
            
            CreateTable(
                "dbo.StrategicDirectionObjectiveIndicators",
                c => new
                    {
                        strategicDirectionObjectiveIndicatorId = c.Guid(nullable: false),
                        strategicDirectionObjectiveId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.strategicDirectionObjectiveIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.StrategicDirectionObjectives", t => t.strategicDirectionObjectiveId)
                .Index(t => t.strategicDirectionObjectiveId)
                .Index(t => t.indicatorId);
            
            CreateTable(
                "dbo.StudentAttributes",
                c => new
                    {
                        studentAttributeId = c.Guid(nullable: false),
                        studentId = c.Guid(nullable: false),
                        studentAttributeTypeId = c.Guid(nullable: false),
                        attributeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.studentAttributeId)
                .ForeignKey("dbo.StudentAttributeTypes", t => t.studentAttributeTypeId)
                .ForeignKey("dbo.Students", t => t.studentId)
                .Index(t => t.studentId)
                .Index(t => t.studentAttributeTypeId);
            
            CreateTable(
                "dbo.StudentAttributeTypes",
                c => new
                    {
                        studentAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.studentAttributeTypeId);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        studentId = c.Guid(nullable: false),
                        lastName = c.String(nullable: false),
                        otherNames = c.String(nullable: false),
                        nationalId = c.String(nullable: false),
                        dateOfBirth = c.DateTime(nullable: false),
                        gender = c.String(),
                    })
                .PrimaryKey(t => t.studentId);
            
            CreateTable(
                "dbo.StudentCertificates",
                c => new
                    {
                        studentCertficateId = c.Guid(nullable: false),
                        studentId = c.Guid(nullable: false),
                        admissionNo = c.String(nullable: false),
                        certificateSerial = c.String(nullable: false),
                        dateIssued = c.DateTime(nullable: false),
                        collected = c.Boolean(nullable: false),
                        dateCollected = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.studentCertficateId)
                .ForeignKey("dbo.Students", t => t.studentId)
                .Index(t => t.studentId);
            
            CreateTable(
                "dbo.StudentContacts",
                c => new
                    {
                        studentContactId = c.Guid(nullable: false),
                        studentId = c.Guid(nullable: false),
                        contactTypeId = c.Guid(nullable: false),
                        studentContactValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.studentContactId)
                .ForeignKey("dbo.ContactTypes", t => t.contactTypeId)
                .ForeignKey("dbo.Students", t => t.studentId)
                .Index(t => t.studentId)
                .Index(t => t.contactTypeId);
            
            CreateTable(
                "dbo.StudentContactTypes",
                c => new
                    {
                        studentContactTypeId = c.Guid(nullable: false),
                        studentContactTypeName = c.String(nullable: false),
                        studentContactTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.studentContactTypeId);
            
            CreateTable(
                "dbo.StudentCourseAdmissions",
                c => new
                    {
                        studentCourseAdmissionId = c.Guid(nullable: false),
                        studentId = c.Guid(nullable: false),
                        courseIntakeId = c.Guid(nullable: false),
                        admissionNo = c.String(nullable: false),
                        courseComplete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.studentCourseAdmissionId)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId)
                .ForeignKey("dbo.Students", t => t.studentId)
                .Index(t => t.studentId)
                .Index(t => t.courseIntakeId);
            
            CreateTable(
                "dbo.StudentCourseInvoices",
                c => new
                    {
                        invoiceId = c.Guid(nullable: false),
                        invoiceNo = c.String(nullable: false),
                        admissionNo = c.String(nullable: false),
                        courseUnitRegistrationId = c.Guid(nullable: false),
                        amount = c.Single(nullable: false),
                        discount = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.invoiceId)
                .ForeignKey("dbo.CourseUnitRegistrations", t => t.courseUnitRegistrationId)
                .Index(t => t.courseUnitRegistrationId);
            
            CreateTable(
                "dbo.StudentCourseSponsors",
                c => new
                    {
                        studentCourseSponsorId = c.Guid(nullable: false),
                        sponsorId = c.Guid(nullable: false),
                        admissionNo = c.String(nullable: false),
                        sponsorAmount = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.studentCourseSponsorId)
                .ForeignKey("dbo.Sponsors", t => t.sponsorId)
                .Index(t => t.sponsorId);
            
            CreateTable(
                "dbo.Subjects",
                c => new
                    {
                        subjectId = c.Guid(nullable: false),
                        subjectCode = c.String(nullable: false),
                        subjectName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.subjectId);
            
            CreateTable(
                "dbo.SubjectTutors",
                c => new
                    {
                        subjectTutorId = c.Guid(nullable: false),
                        tutorId = c.Guid(nullable: false),
                        subjectId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.subjectTutorId)
                .ForeignKey("dbo.Subjects", t => t.subjectId)
                .ForeignKey("dbo.Tutors", t => t.tutorId)
                .Index(t => t.tutorId)
                .Index(t => t.subjectId);
            
            CreateTable(
                "dbo.Tutors",
                c => new
                    {
                        tutorId = c.Guid(nullable: false),
                        lastName = c.String(nullable: false),
                        otherNames = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.tutorId);
            
            CreateTable(
                "dbo.SuperAdmins",
                c => new
                    {
                        superAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.superAdminId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.TargetIndicators",
                c => new
                    {
                        targetIndicatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        targetId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.targetIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId)
                .ForeignKey("dbo.Targets", t => t.targetId)
                .Index(t => t.indicatorId)
                .Index(t => t.targetId);
            
            CreateTable(
                "dbo.Targets",
                c => new
                    {
                        targetId = c.Guid(nullable: false),
                        targetDescription = c.String(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.targetId)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId)
                .Index(t => t.projectIndicatorReportTemplateId);
            
            CreateTable(
                "dbo.TbpIndicatorSubIndicators",
                c => new
                    {
                        tbpIsubIndicatorId = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        primaryIndicatorId = c.Guid(nullable: false),
                        subIndicatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.tbpIsubIndicatorId);
            
            CreateTable(
                "dbo.ThematicReports",
                c => new
                    {
                        thematicReportId = c.Guid(nullable: false),
                        officeDepartmentId = c.Guid(nullable: false),
                        indicatorDisaggregatorId = c.Guid(nullable: false),
                        disaggregatorValue = c.String(nullable: false),
                        dateReported = c.DateTime(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.thematicReportId)
                .ForeignKey("dbo.IndicatorDisaggregators", t => t.indicatorDisaggregatorId)
                .ForeignKey("dbo.OfficeDepartments", t => t.officeDepartmentId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.officeDepartmentId)
                .Index(t => t.indicatorDisaggregatorId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.TrainingAdmins",
                c => new
                    {
                        trainingAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.trainingAdminId)
                .ForeignKey("dbo.People", t => t.personId)
                .Index(t => t.personId);
            
            CreateTable(
                "dbo.TutorAttributes",
                c => new
                    {
                        tutorAttributeId = c.Guid(nullable: false),
                        tutorId = c.Guid(nullable: false),
                        tutorAttributeTypeId = c.Guid(nullable: false),
                        attrributeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.tutorAttributeId)
                .ForeignKey("dbo.TutorAttributeTypes", t => t.tutorAttributeTypeId)
                .ForeignKey("dbo.Tutors", t => t.tutorId)
                .Index(t => t.tutorId)
                .Index(t => t.tutorAttributeTypeId);
            
            CreateTable(
                "dbo.TutorAttributeTypes",
                c => new
                    {
                        tutorAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.tutorAttributeTypeId);
            
            CreateTable(
                "dbo.UnitSubjects",
                c => new
                    {
                        unitSubjectId = c.Guid(nullable: false),
                        unitId = c.Guid(nullable: false),
                        subjectId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.unitSubjectId)
                .ForeignKey("dbo.Subjects", t => t.subjectId)
                .ForeignKey("dbo.Units", t => t.unitId)
                .Index(t => t.unitId)
                .Index(t => t.subjectId);
            
            CreateTable(
                "dbo.UserGroups",
                c => new
                    {
                        userGroupId = c.Guid(nullable: false),
                        groupName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.userGroupId);
            
            CreateTable(
                "dbo.WeeklyActuals",
                c => new
                    {
                        weeklyActualId = c.Guid(nullable: false),
                        weeklyTargetId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                        Indicatorvalue = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.weeklyActualId)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId)
                .ForeignKey("dbo.WeeklyTargets", t => t.weeklyTargetId)
                .Index(t => t.weeklyTargetId)
                .Index(t => t.disaggregatorId);
            
            CreateTable(
                "dbo.WeeklyTargets",
                c => new
                    {
                        weeklyTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        dateFrom = c.DateTime(nullable: false),
                        dateTo = c.DateTime(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.weeklyTargetId)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId)
                .Index(t => t.projectIndicatorReportTemplateId);
            
            CreateTable(
                "dbo.WorkplanNumbers",
                c => new
                    {
                        workplanNmbersId = c.Guid(nullable: false),
                        workplanId = c.Guid(nullable: false),
                        octNum = c.Int(nullable: false),
                        novNum = c.Int(nullable: false),
                        decNum = c.Int(nullable: false),
                        janNum = c.Int(nullable: false),
                        febNum = c.Int(nullable: false),
                        marNum = c.Int(nullable: false),
                        aprNum = c.Int(nullable: false),
                        mayNum = c.Int(nullable: false),
                        junNum = c.Int(nullable: false),
                        julNum = c.Int(nullable: false),
                        augNum = c.Int(nullable: false),
                        sepNum = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.workplanNmbersId)
                .ForeignKey("dbo.Workplans", t => t.workplanId)
                .Index(t => t.workplanId);
            
            CreateTable(
                "dbo.Workplans",
                c => new
                    {
                        workplanId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        businessPlanObjectiveId = c.Guid(nullable: false),
                        activityDescriptionId = c.Guid(nullable: false),
                        activityOutput = c.String(nullable: false),
                        persons = c.String(nullable: false),
                        accountDescriptionId = c.Guid(nullable: false),
                        unitCost = c.Single(nullable: false),
                        riskAssumptions = c.String(nullable: false),
                        octNum = c.Int(nullable: false),
                        novNum = c.Int(nullable: false),
                        decNum = c.Int(nullable: false),
                        janNum = c.Int(nullable: false),
                        febNum = c.Int(nullable: false),
                        marNum = c.Int(nullable: false),
                        aprNum = c.Int(nullable: false),
                        mayNum = c.Int(nullable: false),
                        junNum = c.Int(nullable: false),
                        julNum = c.Int(nullable: false),
                        augNum = c.Int(nullable: false),
                        sepNum = c.Int(nullable: false),
                        OctUnit = c.Int(nullable: false),
                        novUnit = c.Int(nullable: false),
                        decUnit = c.Int(nullable: false),
                        janUnit = c.Int(nullable: false),
                        febUnit = c.Int(nullable: false),
                        marUnit = c.Int(nullable: false),
                        aprUnit = c.Int(nullable: false),
                        mayUnit = c.Int(nullable: false),
                        junUnit = c.Int(nullable: false),
                        julUnit = c.Int(nullable: false),
                        augUnit = c.Int(nullable: false),
                        sepUnit = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.workplanId)
                .ForeignKey("dbo.AccountDescriptions", t => t.accountDescriptionId)
                .ForeignKey("dbo.ActivityDescriptions", t => t.activityDescriptionId)
                .ForeignKey("dbo.BusinessPlanObjectives", t => t.businessPlanObjectiveId)
                .ForeignKey("dbo.Projects", t => t.projectId)
                .Index(t => t.projectId)
                .Index(t => t.businessPlanObjectiveId)
                .Index(t => t.activityDescriptionId)
                .Index(t => t.accountDescriptionId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WorkplanNumbers", "workplanId", "dbo.Workplans");
            DropForeignKey("dbo.Workplans", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Workplans", "businessPlanObjectiveId", "dbo.BusinessPlanObjectives");
            DropForeignKey("dbo.Workplans", "activityDescriptionId", "dbo.ActivityDescriptions");
            DropForeignKey("dbo.Workplans", "accountDescriptionId", "dbo.AccountDescriptions");
            DropForeignKey("dbo.WeeklyActuals", "weeklyTargetId", "dbo.WeeklyTargets");
            DropForeignKey("dbo.WeeklyTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.WeeklyActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.UnitSubjects", "unitId", "dbo.Units");
            DropForeignKey("dbo.UnitSubjects", "subjectId", "dbo.Subjects");
            DropForeignKey("dbo.TutorAttributes", "tutorId", "dbo.Tutors");
            DropForeignKey("dbo.TutorAttributes", "tutorAttributeTypeId", "dbo.TutorAttributeTypes");
            DropForeignKey("dbo.TrainingAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.ThematicReports", "personId", "dbo.People");
            DropForeignKey("dbo.ThematicReports", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.ThematicReports", "indicatorDisaggregatorId", "dbo.IndicatorDisaggregators");
            DropForeignKey("dbo.TargetIndicators", "targetId", "dbo.Targets");
            DropForeignKey("dbo.Targets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.TargetIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.SuperAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.SubjectTutors", "tutorId", "dbo.Tutors");
            DropForeignKey("dbo.SubjectTutors", "subjectId", "dbo.Subjects");
            DropForeignKey("dbo.StudentCourseSponsors", "sponsorId", "dbo.Sponsors");
            DropForeignKey("dbo.StudentCourseInvoices", "courseUnitRegistrationId", "dbo.CourseUnitRegistrations");
            DropForeignKey("dbo.StudentCourseAdmissions", "studentId", "dbo.Students");
            DropForeignKey("dbo.StudentCourseAdmissions", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.StudentContacts", "studentId", "dbo.Students");
            DropForeignKey("dbo.StudentContacts", "contactTypeId", "dbo.ContactTypes");
            DropForeignKey("dbo.StudentCertificates", "studentId", "dbo.Students");
            DropForeignKey("dbo.StudentAttributes", "studentId", "dbo.Students");
            DropForeignKey("dbo.StudentAttributes", "studentAttributeTypeId", "dbo.StudentAttributeTypes");
            DropForeignKey("dbo.StrategicDirectionObjectiveIndicators", "strategicDirectionObjectiveId", "dbo.StrategicDirectionObjectives");
            DropForeignKey("dbo.StrategicDirectionObjectiveIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.StrategicDirectionIndicators", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.StrategicDirectionIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.StrategicDirectionIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.SponsorAttributes", "sponsorId", "dbo.Sponsors");
            DropForeignKey("dbo.SponsorAttributes", "sponsorAttributeTypeId", "dbo.SponsorAttributeTypes");
            DropForeignKey("dbo.SponsorAddresses", "sponsorId", "dbo.Sponsors");
            DropForeignKey("dbo.SponsorAddresses", "contactTypeId", "dbo.ContactTypes");
            DropForeignKey("dbo.Simulators", "personId", "dbo.People");
            DropForeignKey("dbo.SemiAnnualActuals", "semiAnnualTargetId", "dbo.SemiAnnualTargets");
            DropForeignKey("dbo.SemiAnnualTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.SemiAnnualTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.SemiAnnualActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.ReportTemplateIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.ReportTemplateIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.ReportTemplateIndicators", "indicatorReportTemplateId", "dbo.IndicatorReportTemplates");
            DropForeignKey("dbo.ReportTemplateIndicatorAggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.QuarterlyActuals", "quarterlyTargetId", "dbo.QuarterlyTargets");
            DropForeignKey("dbo.QuarterlyTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.QuarterlyTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.QuarterlyActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.ProposalUserGroups", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalSupportOffices", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSubmittingOffices", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalSubmittingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSubmissions", "personId", "dbo.People");
            DropForeignKey("dbo.ProposalSubmissions", "proposalSubmissionTypeId", "dbo.ProposalSubmissionTypes");
            DropForeignKey("dbo.ProposalSubmissions", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalStrategicDirections", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.ProposalStrategicDirections", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalReviewerComments", "personId", "dbo.People");
            DropForeignKey("dbo.ProposalReviewerComments", "proposalReviewerId", "dbo.ProposalReviewers");
            DropForeignKey("dbo.ProposalReviewers", "reviewerId", "dbo.People");
            DropForeignKey("dbo.ProposalReviewers", "readerId", "dbo.People");
            DropForeignKey("dbo.ProposalReviewers", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalReviewers", "assigner", "dbo.People");
            DropForeignKey("dbo.ProposalObjectives", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalManagers", "personId", "dbo.People");
            DropForeignKey("dbo.ProposalLocations", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalLocations", "locationId", "dbo.Locations");
            DropForeignKey("dbo.ProposalImplementingOffices", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalFeedbacks", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalDonors", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalDonors", "donorId", "dbo.Donors");
            DropForeignKey("dbo.ProposalCorecepients", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalAssistantReviewers", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalAssistantReviewers", "personId", "dbo.People");
            DropForeignKey("dbo.ProjectUserGroups", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectStrategicObjectives", "strategicDirectionObjectiveId", "dbo.StrategicDirectionObjectives");
            DropForeignKey("dbo.ProjectStrategicObjectives", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInterventionAreas", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInterventionAreas", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.ProjectIndicatorValues", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicatorValues", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.DisaggregatorSets", "ProjectIndicatorValue_Id", "dbo.ProjectIndicatorValues");
            DropForeignKey("dbo.DisaggregatorSets", "disaggregator2_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.DisaggregatorSets", "disaggregator1_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.ProjectIndicatorSubIndicators", "projectIndicatorId", "dbo.ProjectIndicators");
            DropForeignKey("dbo.ProjectIndicatorSubIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.ProjectIndicatorAggregators", "projectIndicatorId", "dbo.ProjectIndicators");
            DropForeignKey("dbo.ProjectIndicators", "secondDisaggregator_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.ProjectIndicators", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.ProjectIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.ProjectIndicators", "firstDisaggregator_Id", "dbo.Disaggregators");
            DropForeignKey("dbo.ProjectIndicators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.ProjectIndicatorAggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.ProjectCoRecepients", "projectRecepientTypeId", "dbo.ProjectRecepientTypes");
            DropForeignKey("dbo.ProjectCoRecepients", "ProjectId", "dbo.Projects");
            DropForeignKey("dbo.ProgramProposals", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.Proposals", "receivedBy", "dbo.People");
            DropForeignKey("dbo.Proposals", "proposalStatusId", "dbo.ProposalStatus");
            DropForeignKey("dbo.Proposals", "personId", "dbo.People");
            DropForeignKey("dbo.Proposals", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ProgramProposals", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramProjects", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProgramProjects", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramInterventionAreas", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramInterventionAreas", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.ProgramIndicatorSubIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.ProgramIndicatorSubIndicators", "programMonitoringIndicatorId", "dbo.ProgramMonitoringIndicators");
            DropForeignKey("dbo.ProgramMonitoringIndicators", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.ProgramMonitoringIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.PersonNotifications", "personId", "dbo.People");
            DropForeignKey("dbo.PersonNotifications", "messageTypeId", "dbo.MessageTypes");
            DropForeignKey("dbo.PartnerContacts", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.PartnerContacts", "contactTypeId", "dbo.ContactTypes");
            DropForeignKey("dbo.PartnerAttributes", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.PartnerAttributes", "partnerAttributeTypeId", "dbo.PartnerAttributeTypes");
            DropForeignKey("dbo.PartnerApportionments", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.OrganisationContacts", "organisationId", "dbo.Organisations");
            DropForeignKey("dbo.OrganisationActivities", "organisationId", "dbo.Organisations");
            DropForeignKey("dbo.OrganisationActivities", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.OfficeProgramIndicators", "officeProgramId", "dbo.OfficePrograms");
            DropForeignKey("dbo.OfficePrograms", "programmeId", "dbo.Programmes");
            DropForeignKey("dbo.OfficePrograms", "personId", "dbo.People");
            DropForeignKey("dbo.OfficePrograms", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.OfficeProgramIndicators", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.OfficeProgramIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.OfficeInterventionAreas", "keyInterventionAreaId", "dbo.KeyInterventionAreas");
            DropForeignKey("dbo.OfficeInterventionAreas", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.Indicators", "OfficeIndicatorSubIndicator_Id", "dbo.OfficeIndicatorSubIndicators");
            DropForeignKey("dbo.OfficeIndicatorSubIndicators", "officeMonitoringIndicatorId", "dbo.OfficeMonitoringIndicators");
            DropForeignKey("dbo.OfficeMonitoringIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.OfficeMonitoringIndicators", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.MonthlyTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Indicators", "MonthlyTarget_monthlyTargetId", "dbo.MonthlyTargets");
            DropForeignKey("dbo.MonthlyTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.MonthlyActuals", "projectId", "dbo.Projects");
            DropForeignKey("dbo.MonthlyActuals", "indicatorDisaggregatorId", "dbo.IndicatorDisaggregators");
            DropForeignKey("dbo.MonthlyActuals", "financialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ManagementUnitAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.ManagementUnitAdmins", "managingUnitId", "dbo.ManagingUnits");
            DropForeignKey("dbo.KeyInterventionAreas", "focusAreaId", "dbo.FocusAreas");
            DropForeignKey("dbo.IndicatorValues", "projectId", "dbo.Projects");
            DropForeignKey("dbo.IndicatorTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.IndicatorSubIndicators", "subIndicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorSubIndicators", "primaryIndicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorReferences", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorReferences", "agencyId", "dbo.Agencies");
            DropForeignKey("dbo.IndicatorManagers", "personId", "dbo.People");
            DropForeignKey("dbo.IndicatorDisaggregators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorDisaggregators", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.IndicatorAlias", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorAggregators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorAggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.HQAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.HealthSystemBlockIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.HealthSystemBlockIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.HealthSystemBlockIndicators", "healthSystemBlockId", "dbo.HealthSystemBlocks");
            DropForeignKey("dbo.FriendOfAmrefOrganisationContactPersons", "organisationId", "dbo.Organisations");
            DropForeignKey("dbo.FriendOfAmrefOrganisationContactPersons", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.FriendOfAmrefExternalContacts", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.FriendOfAmrefContacts", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.FrActions", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.FriendOfAmrefs", "personId", "dbo.People");
            DropForeignKey("dbo.FriendOfAmrefs", "friendOfAmrefTypeId", "dbo.FriendOfAmrefTypes");
            DropForeignKey("dbo.FriendOfAmrefs", "countryId", "dbo.Countries");
            DropForeignKey("dbo.FocusAreaIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.FocusAreaIndicators", "focusAreaId", "dbo.FocusAreas");
            DropForeignKey("dbo.FeeItems", "courseUnitId", "dbo.CourseUnits");
            DropForeignKey("dbo.ExamSeries", "examId", "dbo.Exams");
            DropForeignKey("dbo.EvaluationResults", "projectEvaluationId", "dbo.ProjectEvaluations");
            DropForeignKey("dbo.ProjectEvaluations", "evaluationTypeId", "dbo.EvaluationTypes");
            DropForeignKey("dbo.DepartmentIndicatorValues", "OfficeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.DepartmentIndicatorValues", "departmentThemeIndicatorId", "dbo.DepartmentThemeIndicators");
            DropForeignKey("dbo.DepartmentThemeIndicators", "themeId", "dbo.Themes");
            DropForeignKey("dbo.DepartmentThemeIndicators", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.DepartmentThemeIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.DepartmentIndicatorValues", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.Indicators", "indicatorStatusId", "dbo.IndicatorStatus");
            DropForeignKey("dbo.DepartmentIndicatorValues", "financialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.Disaggregators", "DepartmentIndicatorValue_Id", "dbo.DepartmentIndicatorValues");
            DropForeignKey("dbo.CourseUnits", "unitId", "dbo.Units");
            DropForeignKey("dbo.CourseUnits", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CourseUnitRegistrations", "unitId", "dbo.Units");
            DropForeignKey("dbo.CourseUnitRegistrations", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.CourseUnitIntakes", "unitId", "dbo.Units");
            DropForeignKey("dbo.CourseUnitIntakes", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.CourseSubExams", "courseExamId", "dbo.CourseExams");
            DropForeignKey("dbo.CoursePartners", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.CoursePartners", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CourseIntakePartnerApportionments", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.CourseIntakePartnerApportionments", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.CourseIntakes", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CourseExams", "examId", "dbo.Exams");
            DropForeignKey("dbo.CourseExams", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CourseAttributes", "courseId", "dbo.Courses");
            DropForeignKey("dbo.Courses", "managingUnitId", "dbo.ManagingUnits");
            DropForeignKey("dbo.Courses", "courseTypeId", "dbo.CourseTypes");
            DropForeignKey("dbo.CourseAttributes", "courseAttributeTypeId", "dbo.CourseAttributeTypes");
            DropForeignKey("dbo.CountryAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.CountryAdmins", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.BusinessPlanObjectives", "objectiveId", "dbo.Objectives");
            DropForeignKey("dbo.Objectives", "focusAreaId", "dbo.FocusAreas");
            DropForeignKey("dbo.BusinessPlanObjectives", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.BusinessPlanKeyInterventions", "businessPlanKeyResultId", "dbo.BusinessPlanKeyResults");
            DropForeignKey("dbo.BusinessPlanKeyResults", "strategicDirectionObjectiveId", "dbo.StrategicDirectionObjectives");
            DropForeignKey("dbo.BusinessPlanHealthSystemBlocks", "healthSystemBlockId", "dbo.HealthSystemBlocks");
            DropForeignKey("dbo.BusinessPlanHealthSystemBlocks", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.BusinessPlanFocusAreas", "focusAreaId", "dbo.FocusAreas");
            DropForeignKey("dbo.FocusAreas", "StrategicDirectionObjectiveId", "dbo.StrategicDirectionObjectives");
            DropForeignKey("dbo.StrategicDirectionObjectives", "businessPlanStrategicDirectionId", "dbo.BusinessPlanStrategicDirections");
            DropForeignKey("dbo.BusinessPlanStrategicDirections", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.BusinessPlanStrategicDirections", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.BusinessPlanFocusAreas", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.BusinessPlans", "businessPlanStatusId", "dbo.BusinessPlanStatus");
            DropForeignKey("dbo.ApproveProjectMonthlyActuals", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ApproveProjectMonthlyActuals", "personId", "dbo.People");
            DropForeignKey("dbo.ApproveProjectMonthlyActuals", "financialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ApproveDepartmentUpdates", "personId", "dbo.People");
            DropForeignKey("dbo.ApproveDepartmentUpdates", "officeDepartmentId", "dbo.OfficeDepartments");
            DropForeignKey("dbo.OfficeDepartments", "personId", "dbo.People");
            DropForeignKey("dbo.OfficeDepartments", "departmentId", "dbo.Departments");
            DropForeignKey("dbo.Departments", "personId", "dbo.People");
            DropForeignKey("dbo.OfficeDepartments", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ApproveDepartmentUpdates", "financialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.AnnualActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.AnnualActuals", "AnnualTargetId", "dbo.AnnualTargets");
            DropForeignKey("dbo.AnnualTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.ProjectIndicatorReportTemplates", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectSupportOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectSubRecepients", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectStrategicDirections", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.ProjectStrategicDirections", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Projects", "projectStatusId", "dbo.ProjectStatus");
            DropForeignKey("dbo.ProjectResearchQuestions", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Projects", "projectRecepientTypeId", "dbo.ProjectRecepientTypes");
            DropForeignKey("dbo.ProjectPartners", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutputs", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutcomes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectObjectives", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectMilestones", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectMilestones", "projectMemberId", "dbo.ProjectMembers");
            DropForeignKey("dbo.ProjectMembers", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectMembers", "projectRoleId", "dbo.ProjectRoles");
            DropForeignKey("dbo.ProjectMembers", "personId", "dbo.People");
            DropForeignKey("dbo.ProjectLocations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLocations", "locationId", "dbo.Locations");
            DropForeignKey("dbo.Locations", "locationLevelId", "dbo.LocationLevels");
            DropForeignKey("dbo.LocationLevels", "locationTypeId", "dbo.LocationTypes");
            DropForeignKey("dbo.Locations", "countryId", "dbo.Countries");
            DropForeignKey("dbo.ProjectLessons", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInnovations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectImplementingOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectHeathSystemBlocks", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectHeathSystemBlocks", "healthSystemBlockId", "dbo.HealthSystemBlocks");
            DropForeignKey("dbo.ProjectDonors", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDonors", "donorId", "dbo.Donors");
            DropForeignKey("dbo.Donors", "donorCategoryTypeId", "dbo.DonorCategoryTypes");
            DropForeignKey("dbo.ProjectDocuments", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDocuments", "categoryId", "dbo.Categories");
            DropForeignKey("dbo.ProjectCountries", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectCountries", "countryId", "dbo.Countries");
            DropForeignKey("dbo.ProjectChallenges", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAttributes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAttributes", "projectAttributeTypeId", "dbo.ProjectAttributeTypes");
            DropForeignKey("dbo.ProjectAnnualBudgets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAnnualBudgets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.ProjectActivities", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectActivities", "personId", "dbo.People");
            DropForeignKey("dbo.ProjectAchievements", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Projects", "personId", "dbo.People");
            DropForeignKey("dbo.ProjectIndicatorReportTemplates", "indicatorReportTemplateId", "dbo.IndicatorReportTemplates");
            DropForeignKey("dbo.AnnualTargets", "FinancialYears_Id", "dbo.FinancialYears");
            DropForeignKey("dbo.AmrefOffices", "personId", "dbo.People");
            DropForeignKey("dbo.UserRoles", "personId", "dbo.People");
            DropForeignKey("dbo.AmrefOffices", "countryId", "dbo.Countries");
            DropForeignKey("dbo.Countries", "countryStatusId", "dbo.CountryStatus");
            DropForeignKey("dbo.AmrefOffices", "amrefOfficeTypeId", "dbo.AmrefOfficeTypes");
            DropForeignKey("dbo.AggregatorDisaggregators", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.AggregatorDisaggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.Disaggregators", "Aggregator_Id", "dbo.Aggregators");
            DropForeignKey("dbo.Agencies", "agencyStatusId", "dbo.AgencyStatus");
            DropForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionId", "dbo.ActivityDescriptions");
            DropForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionCodeTypeId", "dbo.ActivityDescriptionCodeTypes");
            DropForeignKey("dbo.AccountDescriptions", "accountCategoryId", "dbo.AccountCategories");
            DropForeignKey("dbo.AccountCategoryCodes", "accountCategoryCodeTypeId", "dbo.AccountCategoryCodeTypes");
            DropForeignKey("dbo.AccountCategoryCodes", "accountCategoryId", "dbo.AccountCategories");
            DropIndex("dbo.Workplans", new[] { "accountDescriptionId" });
            DropIndex("dbo.Workplans", new[] { "activityDescriptionId" });
            DropIndex("dbo.Workplans", new[] { "businessPlanObjectiveId" });
            DropIndex("dbo.Workplans", new[] { "projectId" });
            DropIndex("dbo.WorkplanNumbers", new[] { "workplanId" });
            DropIndex("dbo.WeeklyTargets", new[] { "projectIndicatorReportTemplateId" });
            DropIndex("dbo.WeeklyActuals", new[] { "disaggregatorId" });
            DropIndex("dbo.WeeklyActuals", new[] { "weeklyTargetId" });
            DropIndex("dbo.UnitSubjects", new[] { "subjectId" });
            DropIndex("dbo.UnitSubjects", new[] { "unitId" });
            DropIndex("dbo.TutorAttributes", new[] { "tutorAttributeTypeId" });
            DropIndex("dbo.TutorAttributes", new[] { "tutorId" });
            DropIndex("dbo.TrainingAdmins", new[] { "personId" });
            DropIndex("dbo.ThematicReports", new[] { "personId" });
            DropIndex("dbo.ThematicReports", new[] { "indicatorDisaggregatorId" });
            DropIndex("dbo.ThematicReports", new[] { "officeDepartmentId" });
            DropIndex("dbo.Targets", new[] { "projectIndicatorReportTemplateId" });
            DropIndex("dbo.TargetIndicators", new[] { "targetId" });
            DropIndex("dbo.TargetIndicators", new[] { "indicatorId" });
            DropIndex("dbo.SuperAdmins", new[] { "personId" });
            DropIndex("dbo.SubjectTutors", new[] { "subjectId" });
            DropIndex("dbo.SubjectTutors", new[] { "tutorId" });
            DropIndex("dbo.StudentCourseSponsors", new[] { "sponsorId" });
            DropIndex("dbo.StudentCourseInvoices", new[] { "courseUnitRegistrationId" });
            DropIndex("dbo.StudentCourseAdmissions", new[] { "courseIntakeId" });
            DropIndex("dbo.StudentCourseAdmissions", new[] { "studentId" });
            DropIndex("dbo.StudentContacts", new[] { "contactTypeId" });
            DropIndex("dbo.StudentContacts", new[] { "studentId" });
            DropIndex("dbo.StudentCertificates", new[] { "studentId" });
            DropIndex("dbo.StudentAttributes", new[] { "studentAttributeTypeId" });
            DropIndex("dbo.StudentAttributes", new[] { "studentId" });
            DropIndex("dbo.StrategicDirectionObjectiveIndicators", new[] { "indicatorId" });
            DropIndex("dbo.StrategicDirectionObjectiveIndicators", new[] { "strategicDirectionObjectiveId" });
            DropIndex("dbo.StrategicDirectionIndicators", new[] { "indicatorTypeId" });
            DropIndex("dbo.StrategicDirectionIndicators", new[] { "indicatorId" });
            DropIndex("dbo.StrategicDirectionIndicators", new[] { "strategicDirectionId" });
            DropIndex("dbo.SponsorAttributes", new[] { "sponsorAttributeTypeId" });
            DropIndex("dbo.SponsorAttributes", new[] { "sponsorId" });
            DropIndex("dbo.SponsorAddresses", new[] { "contactTypeId" });
            DropIndex("dbo.SponsorAddresses", new[] { "sponsorId" });
            DropIndex("dbo.Simulators", new[] { "personId" });
            DropIndex("dbo.SemiAnnualTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.SemiAnnualTargets", new[] { "projectIndicatorReportTemplateId" });
            DropIndex("dbo.SemiAnnualActuals", new[] { "disaggregatorId" });
            DropIndex("dbo.SemiAnnualActuals", new[] { "semiAnnualTargetId" });
            DropIndex("dbo.ReportTemplateIndicators", new[] { "indicatorTypeId" });
            DropIndex("dbo.ReportTemplateIndicators", new[] { "indicatorId" });
            DropIndex("dbo.ReportTemplateIndicators", new[] { "indicatorReportTemplateId" });
            DropIndex("dbo.ReportTemplateIndicatorAggregators", new[] { "aggregatorId" });
            DropIndex("dbo.QuarterlyTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.QuarterlyTargets", new[] { "projectIndicatorReportTemplateId" });
            DropIndex("dbo.QuarterlyActuals", new[] { "disaggregatorId" });
            DropIndex("dbo.QuarterlyActuals", new[] { "quarterlyTargetId" });
            DropIndex("dbo.ProposalUserGroups", new[] { "proposalId" });
            DropIndex("dbo.ProposalSupportOffices", new[] { "amrefOfficeId" });
            DropIndex("dbo.ProposalSupportOffices", new[] { "proposalId" });
            DropIndex("dbo.ProposalSubmittingOffices", new[] { "amrefOfficeId" });
            DropIndex("dbo.ProposalSubmittingOffices", new[] { "proposalId" });
            DropIndex("dbo.ProposalSubmissions", new[] { "personId" });
            DropIndex("dbo.ProposalSubmissions", new[] { "proposalSubmissionTypeId" });
            DropIndex("dbo.ProposalSubmissions", new[] { "proposalId" });
            DropIndex("dbo.ProposalStrategicDirections", new[] { "strategicDirectionId" });
            DropIndex("dbo.ProposalStrategicDirections", new[] { "proposalId" });
            DropIndex("dbo.ProposalReviewers", new[] { "assigner" });
            DropIndex("dbo.ProposalReviewers", new[] { "readerId" });
            DropIndex("dbo.ProposalReviewers", new[] { "reviewerId" });
            DropIndex("dbo.ProposalReviewers", new[] { "proposalId" });
            DropIndex("dbo.ProposalReviewerComments", new[] { "personId" });
            DropIndex("dbo.ProposalReviewerComments", new[] { "proposalReviewerId" });
            DropIndex("dbo.ProposalObjectives", new[] { "proposalId" });
            DropIndex("dbo.ProposalManagers", new[] { "personId" });
            DropIndex("dbo.ProposalLocations", new[] { "locationId" });
            DropIndex("dbo.ProposalLocations", new[] { "proposalId" });
            DropIndex("dbo.ProposalImplementingOffices", new[] { "amrefOfficeId" });
            DropIndex("dbo.ProposalImplementingOffices", new[] { "proposalId" });
            DropIndex("dbo.ProposalFeedbacks", new[] { "proposalId" });
            DropIndex("dbo.ProposalDonors", new[] { "donorId" });
            DropIndex("dbo.ProposalDonors", new[] { "proposalId" });
            DropIndex("dbo.ProposalCorecepients", new[] { "proposalId" });
            DropIndex("dbo.ProposalAssistantReviewers", new[] { "personId" });
            DropIndex("dbo.ProposalAssistantReviewers", new[] { "proposalId" });
            DropIndex("dbo.ProjectUserGroups", new[] { "projectId" });
            DropIndex("dbo.ProjectStrategicObjectives", new[] { "strategicDirectionObjectiveId" });
            DropIndex("dbo.ProjectStrategicObjectives", new[] { "projectId" });
            DropIndex("dbo.ProjectInterventionAreas", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.ProjectInterventionAreas", new[] { "projectId" });
            DropIndex("dbo.DisaggregatorSets", new[] { "ProjectIndicatorValue_Id" });
            DropIndex("dbo.DisaggregatorSets", new[] { "disaggregator2_Id" });
            DropIndex("dbo.DisaggregatorSets", new[] { "disaggregator1_Id" });
            DropIndex("dbo.ProjectIndicatorValues", new[] { "indicatorId" });
            DropIndex("dbo.ProjectIndicatorValues", new[] { "projectId" });
            DropIndex("dbo.ProjectIndicatorSubIndicators", new[] { "indicatorId" });
            DropIndex("dbo.ProjectIndicatorSubIndicators", new[] { "projectIndicatorId" });
            DropIndex("dbo.ProjectIndicators", new[] { "secondDisaggregator_Id" });
            DropIndex("dbo.ProjectIndicators", new[] { "firstDisaggregator_Id" });
            DropIndex("dbo.ProjectIndicators", new[] { "aggregatorId" });
            DropIndex("dbo.ProjectIndicators", new[] { "projectId" });
            DropIndex("dbo.ProjectIndicators", new[] { "indicatorTypeId" });
            DropIndex("dbo.ProjectIndicators", new[] { "indicatorId" });
            DropIndex("dbo.ProjectIndicatorAggregators", new[] { "aggregatorId" });
            DropIndex("dbo.ProjectIndicatorAggregators", new[] { "projectIndicatorId" });
            DropIndex("dbo.ProjectCoRecepients", new[] { "ProjectId" });
            DropIndex("dbo.ProjectCoRecepients", new[] { "projectRecepientTypeId" });
            DropIndex("dbo.Proposals", new[] { "receivedBy" });
            DropIndex("dbo.Proposals", new[] { "fincancialYearId" });
            DropIndex("dbo.Proposals", new[] { "personId" });
            DropIndex("dbo.Proposals", new[] { "proposalStatusId" });
            DropIndex("dbo.ProgramProposals", new[] { "officeProgramId" });
            DropIndex("dbo.ProgramProposals", new[] { "proposalId" });
            DropIndex("dbo.ProgramProjects", new[] { "officeProgramId" });
            DropIndex("dbo.ProgramProjects", new[] { "projectId" });
            DropIndex("dbo.ProgramInterventionAreas", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.ProgramInterventionAreas", new[] { "officeProgramId" });
            DropIndex("dbo.ProgramMonitoringIndicators", new[] { "indicatorId" });
            DropIndex("dbo.ProgramMonitoringIndicators", new[] { "officeProgramId" });
            DropIndex("dbo.ProgramIndicatorSubIndicators", new[] { "indicatorId" });
            DropIndex("dbo.ProgramIndicatorSubIndicators", new[] { "programMonitoringIndicatorId" });
            DropIndex("dbo.PersonNotifications", new[] { "messageTypeId" });
            DropIndex("dbo.PersonNotifications", new[] { "personId" });
            DropIndex("dbo.PartnerContacts", new[] { "contactTypeId" });
            DropIndex("dbo.PartnerContacts", new[] { "partnerId" });
            DropIndex("dbo.PartnerAttributes", new[] { "partnerAttributeTypeId" });
            DropIndex("dbo.PartnerAttributes", new[] { "partnerId" });
            DropIndex("dbo.PartnerApportionments", new[] { "partnerId" });
            DropIndex("dbo.OrganisationContacts", new[] { "organisationId" });
            DropIndex("dbo.OrganisationActivities", new[] { "friendOfAmrefId" });
            DropIndex("dbo.OrganisationActivities", new[] { "organisationId" });
            DropIndex("dbo.OfficePrograms", new[] { "personId" });
            DropIndex("dbo.OfficePrograms", new[] { "programmeId" });
            DropIndex("dbo.OfficePrograms", new[] { "amrefOfficeId" });
            DropIndex("dbo.OfficeProgramIndicators", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.OfficeProgramIndicators", new[] { "indicatorId" });
            DropIndex("dbo.OfficeProgramIndicators", new[] { "officeProgramId" });
            DropIndex("dbo.OfficeInterventionAreas", new[] { "keyInterventionAreaId" });
            DropIndex("dbo.OfficeInterventionAreas", new[] { "amrefOfficeId" });
            DropIndex("dbo.OfficeMonitoringIndicators", new[] { "indicatorId" });
            DropIndex("dbo.OfficeMonitoringIndicators", new[] { "amrefOfficeId" });
            DropIndex("dbo.OfficeIndicatorSubIndicators", new[] { "officeMonitoringIndicatorId" });
            DropIndex("dbo.MonthlyTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.MonthlyTargets", new[] { "projectId" });
            DropIndex("dbo.MonthlyActuals", new[] { "indicatorDisaggregatorId" });
            DropIndex("dbo.MonthlyActuals", new[] { "projectId" });
            DropIndex("dbo.MonthlyActuals", new[] { "financialYearId" });
            DropIndex("dbo.ManagementUnitAdmins", new[] { "managingUnitId" });
            DropIndex("dbo.ManagementUnitAdmins", new[] { "personId" });
            DropIndex("dbo.KeyInterventionAreas", new[] { "focusAreaId" });
            DropIndex("dbo.IndicatorValues", new[] { "projectId" });
            DropIndex("dbo.IndicatorTargets", new[] { "projectId" });
            DropIndex("dbo.IndicatorSubIndicators", new[] { "subIndicatorId" });
            DropIndex("dbo.IndicatorSubIndicators", new[] { "primaryIndicatorId" });
            DropIndex("dbo.IndicatorReferences", new[] { "agencyId" });
            DropIndex("dbo.IndicatorReferences", new[] { "indicatorId" });
            DropIndex("dbo.IndicatorManagers", new[] { "personId" });
            DropIndex("dbo.IndicatorDisaggregators", new[] { "disaggregatorId" });
            DropIndex("dbo.IndicatorDisaggregators", new[] { "indicatorId" });
            DropIndex("dbo.IndicatorAlias", new[] { "indicatorId" });
            DropIndex("dbo.IndicatorAggregators", new[] { "aggregatorId" });
            DropIndex("dbo.IndicatorAggregators", new[] { "indicatorId" });
            DropIndex("dbo.HQAdmins", new[] { "personId" });
            DropIndex("dbo.HealthSystemBlockIndicators", new[] { "indicatorTypeId" });
            DropIndex("dbo.HealthSystemBlockIndicators", new[] { "indicatorId" });
            DropIndex("dbo.HealthSystemBlockIndicators", new[] { "healthSystemBlockId" });
            DropIndex("dbo.FriendOfAmrefOrganisationContactPersons", new[] { "friendOfAmrefId" });
            DropIndex("dbo.FriendOfAmrefOrganisationContactPersons", new[] { "organisationId" });
            DropIndex("dbo.FriendOfAmrefExternalContacts", new[] { "friendOfAmrefId" });
            DropIndex("dbo.FriendOfAmrefContacts", new[] { "friendOfAmrefId" });
            DropIndex("dbo.FriendOfAmrefs", new[] { "personId" });
            DropIndex("dbo.FriendOfAmrefs", new[] { "countryId" });
            DropIndex("dbo.FriendOfAmrefs", new[] { "friendOfAmrefTypeId" });
            DropIndex("dbo.FrActions", new[] { "friendOfAmrefId" });
            DropIndex("dbo.FocusAreaIndicators", new[] { "indicatorId" });
            DropIndex("dbo.FocusAreaIndicators", new[] { "focusAreaId" });
            DropIndex("dbo.FeeItems", new[] { "courseUnitId" });
            DropIndex("dbo.ExamSeries", new[] { "examId" });
            DropIndex("dbo.ProjectEvaluations", new[] { "evaluationTypeId" });
            DropIndex("dbo.EvaluationResults", new[] { "projectEvaluationId" });
            DropIndex("dbo.DepartmentThemeIndicators", new[] { "indicatorId" });
            DropIndex("dbo.DepartmentThemeIndicators", new[] { "themeId" });
            DropIndex("dbo.DepartmentThemeIndicators", new[] { "officeDepartmentId" });
            DropIndex("dbo.Indicators", new[] { "OfficeIndicatorSubIndicator_Id" });
            DropIndex("dbo.Indicators", new[] { "MonthlyTarget_monthlyTargetId" });
            DropIndex("dbo.Indicators", new[] { "indicatorStatusId" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "OfficeDepartmentId" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "indicatorId" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "financialYearId" });
            DropIndex("dbo.DepartmentIndicatorValues", new[] { "departmentThemeIndicatorId" });
            DropIndex("dbo.CourseUnits", new[] { "unitId" });
            DropIndex("dbo.CourseUnits", new[] { "courseId" });
            DropIndex("dbo.CourseUnitRegistrations", new[] { "unitId" });
            DropIndex("dbo.CourseUnitRegistrations", new[] { "courseIntakeId" });
            DropIndex("dbo.CourseUnitIntakes", new[] { "courseIntakeId" });
            DropIndex("dbo.CourseUnitIntakes", new[] { "unitId" });
            DropIndex("dbo.CourseSubExams", new[] { "courseExamId" });
            DropIndex("dbo.CoursePartners", new[] { "partnerId" });
            DropIndex("dbo.CoursePartners", new[] { "courseId" });
            DropIndex("dbo.CourseIntakes", new[] { "courseId" });
            DropIndex("dbo.CourseIntakePartnerApportionments", new[] { "partnerId" });
            DropIndex("dbo.CourseIntakePartnerApportionments", new[] { "courseIntakeId" });
            DropIndex("dbo.CourseExams", new[] { "examId" });
            DropIndex("dbo.CourseExams", new[] { "courseId" });
            DropIndex("dbo.Courses", new[] { "managingUnitId" });
            DropIndex("dbo.Courses", new[] { "courseTypeId" });
            DropIndex("dbo.CourseAttributes", new[] { "courseAttributeTypeId" });
            DropIndex("dbo.CourseAttributes", new[] { "courseId" });
            DropIndex("dbo.CountryAdmins", new[] { "amrefOfficeId" });
            DropIndex("dbo.CountryAdmins", new[] { "personId" });
            DropIndex("dbo.Objectives", new[] { "focusAreaId" });
            DropIndex("dbo.BusinessPlanObjectives", new[] { "objectiveId" });
            DropIndex("dbo.BusinessPlanObjectives", new[] { "businessPlanId" });
            DropIndex("dbo.BusinessPlanKeyResults", new[] { "strategicDirectionObjectiveId" });
            DropIndex("dbo.BusinessPlanKeyInterventions", new[] { "businessPlanKeyResultId" });
            DropIndex("dbo.BusinessPlanHealthSystemBlocks", new[] { "healthSystemBlockId" });
            DropIndex("dbo.BusinessPlanHealthSystemBlocks", new[] { "businessPlanId" });
            DropIndex("dbo.BusinessPlanStrategicDirections", new[] { "strategicDirectionId" });
            DropIndex("dbo.BusinessPlanStrategicDirections", new[] { "businessPlanId" });
            DropIndex("dbo.StrategicDirectionObjectives", new[] { "businessPlanStrategicDirectionId" });
            DropIndex("dbo.FocusAreas", new[] { "StrategicDirectionObjectiveId" });
            DropIndex("dbo.BusinessPlans", new[] { "businessPlanStatusId" });
            DropIndex("dbo.BusinessPlanFocusAreas", new[] { "focusAreaId" });
            DropIndex("dbo.BusinessPlanFocusAreas", new[] { "businessPlanId" });
            DropIndex("dbo.ApproveProjectMonthlyActuals", new[] { "personId" });
            DropIndex("dbo.ApproveProjectMonthlyActuals", new[] { "financialYearId" });
            DropIndex("dbo.ApproveProjectMonthlyActuals", new[] { "projectId" });
            DropIndex("dbo.Departments", new[] { "personId" });
            DropIndex("dbo.OfficeDepartments", new[] { "personId" });
            DropIndex("dbo.OfficeDepartments", new[] { "amrefOfficeId" });
            DropIndex("dbo.OfficeDepartments", new[] { "departmentId" });
            DropIndex("dbo.ApproveDepartmentUpdates", new[] { "personId" });
            DropIndex("dbo.ApproveDepartmentUpdates", new[] { "financialYearId" });
            DropIndex("dbo.ApproveDepartmentUpdates", new[] { "officeDepartmentId" });
            DropIndex("dbo.ProjectSupportOffices", new[] { "amrefOfficeId" });
            DropIndex("dbo.ProjectSupportOffices", new[] { "projectId" });
            DropIndex("dbo.ProjectSubRecepients", new[] { "projectId" });
            DropIndex("dbo.ProjectStrategicDirections", new[] { "strategicDirectionId" });
            DropIndex("dbo.ProjectStrategicDirections", new[] { "projectId" });
            DropIndex("dbo.ProjectResearchQuestions", new[] { "projectId" });
            DropIndex("dbo.ProjectPartners", new[] { "projectId" });
            DropIndex("dbo.ProjectOutputs", new[] { "projectId" });
            DropIndex("dbo.ProjectOutcomes", new[] { "projectId" });
            DropIndex("dbo.ProjectObjectives", new[] { "projectId" });
            DropIndex("dbo.ProjectMilestones", new[] { "projectMemberId" });
            DropIndex("dbo.ProjectMilestones", new[] { "projectId" });
            DropIndex("dbo.ProjectMembers", new[] { "projectRoleId" });
            DropIndex("dbo.ProjectMembers", new[] { "personId" });
            DropIndex("dbo.ProjectMembers", new[] { "projectId" });
            DropIndex("dbo.LocationLevels", new[] { "locationTypeId" });
            DropIndex("dbo.Locations", new[] { "locationLevelId" });
            DropIndex("dbo.Locations", new[] { "countryId" });
            DropIndex("dbo.ProjectLocations", new[] { "locationId" });
            DropIndex("dbo.ProjectLocations", new[] { "projectId" });
            DropIndex("dbo.ProjectLessons", new[] { "projectId" });
            DropIndex("dbo.ProjectInnovations", new[] { "projectId" });
            DropIndex("dbo.ProjectImplementingOffices", new[] { "amrefOfficeId" });
            DropIndex("dbo.ProjectImplementingOffices", new[] { "projectId" });
            DropIndex("dbo.ProjectHeathSystemBlocks", new[] { "healthSystemBlockId" });
            DropIndex("dbo.ProjectHeathSystemBlocks", new[] { "projectId" });
            DropIndex("dbo.Donors", new[] { "donorCategoryTypeId" });
            DropIndex("dbo.ProjectDonors", new[] { "donorId" });
            DropIndex("dbo.ProjectDonors", new[] { "projectId" });
            DropIndex("dbo.ProjectDocuments", new[] { "categoryId" });
            DropIndex("dbo.ProjectDocuments", new[] { "projectId" });
            DropIndex("dbo.ProjectCountries", new[] { "countryId" });
            DropIndex("dbo.ProjectCountries", new[] { "projectId" });
            DropIndex("dbo.ProjectChallenges", new[] { "projectId" });
            DropIndex("dbo.ProjectAttributes", new[] { "projectAttributeTypeId" });
            DropIndex("dbo.ProjectAttributes", new[] { "projectId" });
            DropIndex("dbo.ProjectAnnualBudgets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.ProjectAnnualBudgets", new[] { "projectId" });
            DropIndex("dbo.ProjectActivities", new[] { "personId" });
            DropIndex("dbo.ProjectActivities", new[] { "projectId" });
            DropIndex("dbo.ProjectAchievements", new[] { "projectId" });
            DropIndex("dbo.Projects", new[] { "personId" });
            DropIndex("dbo.Projects", new[] { "projectRecepientTypeId" });
            DropIndex("dbo.Projects", new[] { "projectStatusId" });
            DropIndex("dbo.ProjectIndicatorReportTemplates", new[] { "indicatorReportTemplateId" });
            DropIndex("dbo.ProjectIndicatorReportTemplates", new[] { "projectId" });
            DropIndex("dbo.AnnualTargets", new[] { "FinancialYears_Id" });
            DropIndex("dbo.AnnualTargets", new[] { "projectIndicatorReportTemplateId" });
            DropIndex("dbo.AnnualActuals", new[] { "disaggregatorId" });
            DropIndex("dbo.AnnualActuals", new[] { "AnnualTargetId" });
            DropIndex("dbo.UserRoles", new[] { "personId" });
            DropIndex("dbo.Countries", new[] { "countryStatusId" });
            DropIndex("dbo.AmrefOffices", new[] { "countryId" });
            DropIndex("dbo.AmrefOffices", new[] { "personId" });
            DropIndex("dbo.AmrefOffices", new[] { "amrefOfficeTypeId" });
            DropIndex("dbo.Disaggregators", new[] { "DepartmentIndicatorValue_Id" });
            DropIndex("dbo.Disaggregators", new[] { "Aggregator_Id" });
            DropIndex("dbo.AggregatorDisaggregators", new[] { "disaggregatorId" });
            DropIndex("dbo.AggregatorDisaggregators", new[] { "aggregatorId" });
            DropIndex("dbo.Agencies", new[] { "agencyStatusId" });
            DropIndex("dbo.ActivityDescriptionCodes", new[] { "activityDescriptionId" });
            DropIndex("dbo.ActivityDescriptionCodes", new[] { "activityDescriptionCodeTypeId" });
            DropIndex("dbo.AccountDescriptions", new[] { "accountCategoryId" });
            DropIndex("dbo.AccountCategoryCodes", new[] { "accountCategoryId" });
            DropIndex("dbo.AccountCategoryCodes", new[] { "accountCategoryCodeTypeId" });
            DropTable("dbo.Workplans");
            DropTable("dbo.WorkplanNumbers");
            DropTable("dbo.WeeklyTargets");
            DropTable("dbo.WeeklyActuals");
            DropTable("dbo.UserGroups");
            DropTable("dbo.UnitSubjects");
            DropTable("dbo.TutorAttributeTypes");
            DropTable("dbo.TutorAttributes");
            DropTable("dbo.TrainingAdmins");
            DropTable("dbo.ThematicReports");
            DropTable("dbo.TbpIndicatorSubIndicators");
            DropTable("dbo.Targets");
            DropTable("dbo.TargetIndicators");
            DropTable("dbo.SuperAdmins");
            DropTable("dbo.Tutors");
            DropTable("dbo.SubjectTutors");
            DropTable("dbo.Subjects");
            DropTable("dbo.StudentCourseSponsors");
            DropTable("dbo.StudentCourseInvoices");
            DropTable("dbo.StudentCourseAdmissions");
            DropTable("dbo.StudentContactTypes");
            DropTable("dbo.StudentContacts");
            DropTable("dbo.StudentCertificates");
            DropTable("dbo.Students");
            DropTable("dbo.StudentAttributeTypes");
            DropTable("dbo.StudentAttributes");
            DropTable("dbo.StrategicDirectionObjectiveIndicators");
            DropTable("dbo.StrategicDirectionIndicators");
            DropTable("dbo.SponsorAttributeTypes");
            DropTable("dbo.SponsorAttributes");
            DropTable("dbo.SponsorAddressTypes");
            DropTable("dbo.Sponsors");
            DropTable("dbo.SponsorAddresses");
            DropTable("dbo.Simulators");
            DropTable("dbo.SemiAnnualTargets");
            DropTable("dbo.SemiAnnualActuals");
            DropTable("dbo.ReportTemplateIndicators");
            DropTable("dbo.ReportTemplateIndicatorAggregators");
            DropTable("dbo.QuarterlyTargets");
            DropTable("dbo.QuarterlyActuals");
            DropTable("dbo.ProposalUserGroups");
            DropTable("dbo.ProposalSupportOffices");
            DropTable("dbo.ProposalSubmittingOffices");
            DropTable("dbo.ProposalSubmissionTypes");
            DropTable("dbo.ProposalSubmissions");
            DropTable("dbo.ProposalStrategicDirections");
            DropTable("dbo.ProposalReviewers");
            DropTable("dbo.ProposalReviewerComments");
            DropTable("dbo.ProposalObjectives");
            DropTable("dbo.ProposalManagers");
            DropTable("dbo.ProposalLocations");
            DropTable("dbo.ProposalImplementingOffices");
            DropTable("dbo.ProposalFeedbacks");
            DropTable("dbo.ProposalDonors");
            DropTable("dbo.ProposalCorecepients");
            DropTable("dbo.ProposalAssistantReviewers");
            DropTable("dbo.ProjectUserGroups");
            DropTable("dbo.ProjectStrategicObjectives");
            DropTable("dbo.ProjectInterventionAreas");
            DropTable("dbo.DisaggregatorSets");
            DropTable("dbo.ProjectIndicatorValues");
            DropTable("dbo.ProjectIndicatorSubIndicators");
            DropTable("dbo.ProjectIndicators");
            DropTable("dbo.ProjectIndicatorAggregators");
            DropTable("dbo.ProjectCoRecepients");
            DropTable("dbo.ProposalStatus");
            DropTable("dbo.Proposals");
            DropTable("dbo.ProgramProposals");
            DropTable("dbo.ProgramProjects");
            DropTable("dbo.ProgramInterventionAreas");
            DropTable("dbo.ProgramMonitoringIndicators");
            DropTable("dbo.ProgramIndicatorSubIndicators");
            DropTable("dbo.PersonNotifications");
            DropTable("dbo.PartnerContactTypes");
            DropTable("dbo.PartnerContacts");
            DropTable("dbo.PartnerAttributeTypes");
            DropTable("dbo.PartnerAttributes");
            DropTable("dbo.PartnerApportionments");
            DropTable("dbo.OrganisationContacts");
            DropTable("dbo.OrganisationActivities");
            DropTable("dbo.Programmes");
            DropTable("dbo.OfficePrograms");
            DropTable("dbo.OfficeProgramIndicators");
            DropTable("dbo.OfficeInterventionAreas");
            DropTable("dbo.OfficeMonitoringIndicators");
            DropTable("dbo.OfficeIndicatorSubIndicators");
            DropTable("dbo.MonthlyTargets");
            DropTable("dbo.MonthlyActuals");
            DropTable("dbo.MessageTypes");
            DropTable("dbo.ManagementUnitAdmins");
            DropTable("dbo.KeyInterventionAreas");
            DropTable("dbo.IndicatorValues");
            DropTable("dbo.IndicatorTargets");
            DropTable("dbo.IndicatorSubIndicators");
            DropTable("dbo.IndicatorReferences");
            DropTable("dbo.IndicatorMeasureTypes");
            DropTable("dbo.IndicatorManagers");
            DropTable("dbo.IndicatorDisaggregators");
            DropTable("dbo.IndicatorAlias");
            DropTable("dbo.IndicatorAggregators");
            DropTable("dbo.HQAdmins");
            DropTable("dbo.IndicatorTypes");
            DropTable("dbo.HealthSystemBlockIndicators");
            DropTable("dbo.Organisations");
            DropTable("dbo.FriendOfAmrefOrganisationContactPersons");
            DropTable("dbo.FriendOfAmrefExternalContacts");
            DropTable("dbo.FriendOfAmrefContacts");
            DropTable("dbo.FriendOfAmrefTypes");
            DropTable("dbo.FriendOfAmrefs");
            DropTable("dbo.FrActions");
            DropTable("dbo.FocusAreaIndicators");
            DropTable("dbo.FeeItems");
            DropTable("dbo.ExamSeries");
            DropTable("dbo.EvaluationTypes");
            DropTable("dbo.ProjectEvaluations");
            DropTable("dbo.EvaluationResults");
            DropTable("dbo.Themes");
            DropTable("dbo.DepartmentThemeIndicators");
            DropTable("dbo.IndicatorStatus");
            DropTable("dbo.Indicators");
            DropTable("dbo.DepartmentIndicatorValues");
            DropTable("dbo.DataFrequencies");
            DropTable("dbo.CourseUnitTypes");
            DropTable("dbo.CourseUnits");
            DropTable("dbo.CourseUnitRegistrations");
            DropTable("dbo.Units");
            DropTable("dbo.CourseUnitIntakes");
            DropTable("dbo.CourseSubExams");
            DropTable("dbo.CoursePartners");
            DropTable("dbo.Partners");
            DropTable("dbo.CourseIntakes");
            DropTable("dbo.CourseIntakePartnerApportionments");
            DropTable("dbo.Exams");
            DropTable("dbo.CourseExams");
            DropTable("dbo.ManagingUnits");
            DropTable("dbo.CourseTypes");
            DropTable("dbo.Courses");
            DropTable("dbo.CourseAttributeTypes");
            DropTable("dbo.CourseAttributes");
            DropTable("dbo.CountryAdmins");
            DropTable("dbo.ContactTypes");
            DropTable("dbo.Objectives");
            DropTable("dbo.BusinessPlanObjectives");
            DropTable("dbo.BusinessPlanKeyResults");
            DropTable("dbo.BusinessPlanKeyInterventions");
            DropTable("dbo.BusinessPlanHealthSystemBlocks");
            DropTable("dbo.BusinessPlanStrategicDirections");
            DropTable("dbo.StrategicDirectionObjectives");
            DropTable("dbo.FocusAreas");
            DropTable("dbo.BusinessPlanStatus");
            DropTable("dbo.BusinessPlans");
            DropTable("dbo.BusinessPlanFocusAreas");
            DropTable("dbo.ApproveProjectMonthlyActuals");
            DropTable("dbo.Departments");
            DropTable("dbo.OfficeDepartments");
            DropTable("dbo.ApproveDepartmentUpdates");
            DropTable("dbo.ProjectSupportOffices");
            DropTable("dbo.ProjectSubRecepients");
            DropTable("dbo.StrategicDirections");
            DropTable("dbo.ProjectStrategicDirections");
            DropTable("dbo.ProjectStatus");
            DropTable("dbo.ProjectResearchQuestions");
            DropTable("dbo.ProjectRecepientTypes");
            DropTable("dbo.ProjectPartners");
            DropTable("dbo.ProjectOutputs");
            DropTable("dbo.ProjectOutcomes");
            DropTable("dbo.ProjectObjectives");
            DropTable("dbo.ProjectMilestones");
            DropTable("dbo.ProjectRoles");
            DropTable("dbo.ProjectMembers");
            DropTable("dbo.LocationTypes");
            DropTable("dbo.LocationLevels");
            DropTable("dbo.Locations");
            DropTable("dbo.ProjectLocations");
            DropTable("dbo.ProjectLessons");
            DropTable("dbo.ProjectInnovations");
            DropTable("dbo.ProjectImplementingOffices");
            DropTable("dbo.HealthSystemBlocks");
            DropTable("dbo.ProjectHeathSystemBlocks");
            DropTable("dbo.DonorCategoryTypes");
            DropTable("dbo.Donors");
            DropTable("dbo.ProjectDonors");
            DropTable("dbo.Categories");
            DropTable("dbo.ProjectDocuments");
            DropTable("dbo.ProjectCountries");
            DropTable("dbo.ProjectChallenges");
            DropTable("dbo.ProjectAttributeTypes");
            DropTable("dbo.ProjectAttributes");
            DropTable("dbo.ProjectAnnualBudgets");
            DropTable("dbo.ProjectActivities");
            DropTable("dbo.ProjectAchievements");
            DropTable("dbo.Projects");
            DropTable("dbo.IndicatorReportTemplates");
            DropTable("dbo.ProjectIndicatorReportTemplates");
            DropTable("dbo.FinancialYears");
            DropTable("dbo.AnnualTargets");
            DropTable("dbo.AnnualActuals");
            DropTable("dbo.UserRoles");
            DropTable("dbo.People");
            DropTable("dbo.CountryStatus");
            DropTable("dbo.Countries");
            DropTable("dbo.AmrefOfficeTypes");
            DropTable("dbo.AmrefOffices");
            DropTable("dbo.Disaggregators");
            DropTable("dbo.Aggregators");
            DropTable("dbo.AggregatorDisaggregators");
            DropTable("dbo.AgencyStatus");
            DropTable("dbo.Agencies");
            DropTable("dbo.ActivityLogs");
            DropTable("dbo.ActivityDescriptions");
            DropTable("dbo.ActivityDescriptionCodeTypes");
            DropTable("dbo.ActivityDescriptionCodes");
            DropTable("dbo.AccountDescriptions");
            DropTable("dbo.AccountCategoryCodeTypes");
            DropTable("dbo.AccountCategoryCodes");
            DropTable("dbo.AccountCategories");
        }
    }
}

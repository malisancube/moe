namespace Aims.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ManagementUnitAdmins",
                c => new
                    {
                        managementUnitAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        managingUnitId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.managementUnitAdminId)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true)
                .ForeignKey("dbo.ManagingUnits", t => t.managingUnitId, cascadeDelete: true);
            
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
                "dbo.ManagingUnits",
                c => new
                    {
                        managingUnitId = c.Guid(nullable: false),
                        managingUnitName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.managingUnitId);
            
            CreateTable(
                "dbo.TrainingAdmins",
                c => new
                    {
                        trainingAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.trainingAdminId)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProposalManagers",
                c => new
                    {
                        proposalManagerId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalManagerId)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.ProjectAttributeTypes", t => t.projectAttributeTypeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.ProjectStatus", t => t.projectStatusId, cascadeDelete: true)
                .ForeignKey("dbo.ProjectRecepientTypes", t => t.projectRecepientTypeId, cascadeDelete: true)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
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
                "dbo.ProjectRecepientTypes",
                c => new
                    {
                        projectRecepientTypeId = c.Guid(nullable: false),
                        recepientTypeName = c.String(nullable: false),
                        projectRecepientTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.projectRecepientTypeId);
            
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
                "dbo.ProjectLessons",
                c => new
                    {
                        projectLessonId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        projectLessonName = c.String(),
                    })
                .PrimaryKey(t => t.projectLessonId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.ManagingUnits", t => t.managingUnitId, cascadeDelete: true)
                .ForeignKey("dbo.CourseTypes", t => t.courseTypeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.CourseTypes",
                c => new
                    {
                        courseTypeId = c.Guid(nullable: false),
                        courseTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseTypeId);
            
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
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        categoryId = c.Guid(nullable: false),
                        categoryName = c.String(),
                    })
                .PrimaryKey(t => t.categoryId);
            
            CreateTable(
                "dbo.SuperAdmins",
                c => new
                    {
                        superAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.superAdminId)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId, cascadeDelete: true)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
            CreateTable(
                "dbo.AmrefOffices",
                c => new
                    {
                        amrefOfficeId = c.Guid(nullable: false),
                        amrefOfficeName = c.String(nullable: false),
                        amrefOfficeTypeId = c.Guid(nullable: false),
                        countryId = c.Guid(nullable: false),
                        amrefOfficeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.amrefOfficeId)
                .ForeignKey("dbo.Countries", t => t.countryId, cascadeDelete: true)
                .ForeignKey("dbo.AmrefOfficeTypes", t => t.amrefOfficeTypeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.Countries",
                c => new
                    {
                        countryId = c.Guid(nullable: false),
                        countryName = c.String(nullable: false),
                        countryStatusId = c.Guid(nullable: false),
                        countryActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.countryId)
                .ForeignKey("dbo.CountryStatus", t => t.countryStatusId, cascadeDelete: true);
            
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
                "dbo.AmrefOfficeTypes",
                c => new
                    {
                        amrefOfficeTypeId = c.Guid(nullable: false),
                        AmrefOfficeTypeName = c.String(nullable: false),
                        officeTypeStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.amrefOfficeTypeId);
            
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
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true)
                .ForeignKey("dbo.GroupRoles", t => t.groupRoleId, cascadeDelete: true);
            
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
                    })
                .PrimaryKey(t => t.proposalId)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId, cascadeDelete: true)
                .ForeignKey("dbo.ProposalStatus", t => t.proposalStatusId, cascadeDelete: true)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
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
                "dbo.ProposalStatus",
                c => new
                    {
                        proposalStatusId = c.Guid(nullable: false),
                        proposalStatusName = c.String(nullable: false),
                        statusActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalStatusId);
            
            CreateTable(
                "dbo.GroupRoles",
                c => new
                    {
                        groupRoleId = c.Guid(nullable: false),
                        userGroupId = c.Guid(nullable: false),
                        roleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.groupRoleId);
            
            CreateTable(
                "dbo.UserGroups",
                c => new
                    {
                        userGroupId = c.Guid(nullable: false),
                        groupName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.userGroupId);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        roleId = c.Guid(nullable: false),
                        roleName = c.String(nullable: false),
                        createRight = c.Boolean(nullable: false),
                        editRight = c.Boolean(nullable: false),
                        deleteRight = c.Boolean(nullable: false),
                        GroupRole_groupRoleId = c.Guid(),
                    })
                .PrimaryKey(t => t.roleId)
                .ForeignKey("dbo.GroupRoles", t => t.GroupRole_groupRoleId);
            
            CreateTable(
                "dbo.Units",
                c => new
                    {
                        unitId = c.Guid(nullable: false),
                        unitName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.unitId);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.GroupRoles", t => t.groupRoleId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true)
                .ForeignKey("dbo.Countries", t => t.countryId, cascadeDelete: true)
                .ForeignKey("dbo.FriendOfAmrefTypes", t => t.friendOfAmrefTypeId, cascadeDelete: true);
            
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
                "dbo.BusinessPlans",
                c => new
                    {
                        businessPlanId = c.Guid(nullable: false),
                        businessPlanName = c.String(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        endDate = c.DateTime(nullable: false),
                        businessPlanStatusId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanId)
                .ForeignKey("dbo.BusinessPlanStatus", t => t.businessPlanStatusId, cascadeDelete: true);
            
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
                "dbo.HealthSystemBlocks",
                c => new
                    {
                        healthSystemBlockId = c.Guid(nullable: false),
                        healthSystemBlockName = c.String(nullable: false),
                        healthSystemBlockStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.healthSystemBlockId);
            
            CreateTable(
                "dbo.ProposalFeedbacks",
                c => new
                    {
                        proposalFeedbackId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        proposalFeedbackName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.proposalFeedbackId)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProposalDonors",
                c => new
                    {
                        proposalDonorId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        donorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalDonorId)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true)
                .ForeignKey("dbo.Donors", t => t.donorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.DonorCategoryTypes", t => t.donorCategoryTypeId, cascadeDelete: true);
            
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
                "dbo.ProposalImplementingOffices",
                c => new
                    {
                        proposalImplementingOfficeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalImplementingOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId, cascadeDelete: true)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProposalLocations",
                c => new
                    {
                        proposalLocationId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        locationId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalLocationId)
                .ForeignKey("dbo.Locations", t => t.locationId, cascadeDelete: true)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Countries", t => t.countryId, cascadeDelete: true)
                .ForeignKey("dbo.LocationLevels", t => t.locationLevelId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.LocationTypes", t => t.locationTypeId, cascadeDelete: true);
            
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
                "dbo.ProposalObjectives",
                c => new
                    {
                        proposalObjectiveId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        objective = c.String(nullable: false),
                        active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.proposalObjectiveId)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true);
            
            CreateTable(
                "dbo.AggregatorDisaggregators",
                c => new
                    {
                        aggregatorDisaggregatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.aggregatorDisaggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId, cascadeDelete: true)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId, cascadeDelete: true);
            
            CreateTable(
                "dbo.Aggregators",
                c => new
                    {
                        aggregatorId = c.Guid(nullable: false),
                        aggregatorDescription = c.String(nullable: false),
                        aggregatorStatus = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.aggregatorId);
            
            CreateTable(
                "dbo.Disaggregators",
                c => new
                    {
                        disaggregatorId = c.Guid(nullable: false),
                        disaggregatorDescription = c.String(nullable: false),
                        Aggregator_aggregatorId = c.Guid(),
                    })
                .PrimaryKey(t => t.disaggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.Aggregator_aggregatorId);
            
            CreateTable(
                "dbo.ProposalStrategicDirections",
                c => new
                    {
                        proposalStrategicDirectionId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        strategicDirectionId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalStrategicDirectionId)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId, cascadeDelete: true);
            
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
                "dbo.ProposalSubmissions",
                c => new
                    {
                        proposalSubmissionId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        submissionDate = c.DateTime(nullable: false),
                        docfilename = c.String(),
                        documentVersion = c.String(nullable: false),
                        proposalSubmissionTypeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalSubmissionId)
                .ForeignKey("dbo.ProposalSubmissionTypes", t => t.proposalSubmissionTypeId, cascadeDelete: true)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProposalSupportOffices",
                c => new
                    {
                        proposalSupportOfficeId = c.Guid(nullable: false),
                        proposalId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.proposalSupportOfficeId)
                .ForeignKey("dbo.Proposals", t => t.proposalId, cascadeDelete: true)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ReportTemplateIndicatorAggregators",
                c => new
                    {
                        reportTemplateIndicatorAggregatorId = c.Guid(nullable: false),
                        ReportTemplateIndicatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.reportTemplateIndicatorAggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId, cascadeDelete: true)
                .ForeignKey("dbo.HealthSystemBlocks", t => t.healthSystemBlockId, cascadeDelete: true);
            
            CreateTable(
                "dbo.BusinessPlanStrategicDirections",
                c => new
                    {
                        businessPlanStrategicDirectionId = c.Guid(nullable: false),
                        businessPlanId = c.Guid(nullable: false),
                        StrategicDirectionName = c.String(),
                        strategicDirectionId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.businessPlanStrategicDirectionId)
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId, cascadeDelete: true)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectCountries",
                c => new
                    {
                        projectCountryId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        countryId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectCountryId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.Countries", t => t.countryId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Categories", t => t.categoryId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectDonors",
                c => new
                    {
                        projectDonorId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        donorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectDonorId)
                .ForeignKey("dbo.Donors", t => t.donorId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectHeathSystemBlocks",
                c => new
                    {
                        projectHealthSystemBlockId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        healthSystemBlockId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectHealthSystemBlockId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.HealthSystemBlocks", t => t.healthSystemBlockId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectLocations",
                c => new
                    {
                        projectLocationId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        locationId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectLocationId)
                .ForeignKey("dbo.Locations", t => t.locationId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectPartners",
                c => new
                    {
                        projectPartnerId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        partnerName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectPartnerId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectStrategicDirections",
                c => new
                    {
                        projectStrategicDirectionId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        strategicDirectionId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectStrategicDirectionId)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectSupportOffices",
                c => new
                    {
                        projectSupportOfficeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectSupportOfficeId)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectObjectives",
                c => new
                    {
                        projectObjectiveId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        projectObjectiveName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.projectObjectiveId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectAnnualBudgets",
                c => new
                    {
                        projectAnnualBudgetId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        currencyType = c.String(),
                        amount = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.projectAnnualBudgetId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.AccountCategories", t => t.accountCategoryId, cascadeDelete: true)
                .ForeignKey("dbo.AccountCategoryCodeTypes", t => t.accountCategoryCodeTypeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.AccountCategoryCodeTypes",
                c => new
                    {
                        accountCategoryCodeTypeId = c.Guid(nullable: false),
                        accountCategoryCodeTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountCategoryCodeTypeId);
            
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
                "dbo.ActivityDescriptionCodes",
                c => new
                    {
                        activityDescriptionCodeId = c.Guid(nullable: false),
                        activityDescriptionCodeTypeId = c.Guid(nullable: false),
                        activityDescriptionId = c.Guid(nullable: false),
                        codeValue = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionCodeId)
                .ForeignKey("dbo.ActivityDescriptionCodeTypes", t => t.activityDescriptionCodeTypeId, cascadeDelete: true)
                .ForeignKey("dbo.ActivityDescriptions", t => t.activityDescriptionId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ActivityDescriptionCodeTypes",
                c => new
                    {
                        activityDescriptionCodeTypeId = c.Guid(nullable: false),
                        activityDescriptionCodeTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.activityDescriptionCodeTypeId);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.BusinessPlanObjectives", t => t.businessPlanObjectiveId, cascadeDelete: true)
                .ForeignKey("dbo.AccountDescriptions", t => t.accountDescriptionId, cascadeDelete: true)
                .ForeignKey("dbo.ActivityDescriptions", t => t.activityDescriptionId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId, cascadeDelete: true)
                .ForeignKey("dbo.Objectives", t => t.objectiveId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId, cascadeDelete: true);
            
            CreateTable(
                "dbo.FocusAreas",
                c => new
                    {
                        focusAreaId = c.Guid(nullable: false),
                        focusAreaName = c.String(nullable: false),
                        focusAreaStatus = c.Boolean(nullable: false),
                        strategicDirectionId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.focusAreaId)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId, cascadeDelete: true);
            
            CreateTable(
                "dbo.AccountDescriptions",
                c => new
                    {
                        accountDescriptionId = c.Guid(nullable: false),
                        accountCategoryId = c.Guid(nullable: false),
                        accountDescritionName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.accountDescriptionId)
                .ForeignKey("dbo.AccountCategories", t => t.accountCategoryId, cascadeDelete: true);
            
            CreateTable(
                "dbo.UserRoles",
                c => new
                    {
                        userRoleId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                        groupRoleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.userRoleId)
                .ForeignKey("dbo.GroupRoles", t => t.groupRoleId, cascadeDelete: true)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
            CreateTable(
                "dbo.IndicatorManagers",
                c => new
                    {
                        indicatorManagerId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorManagerId)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
            CreateTable(
                "dbo.HQAdmins",
                c => new
                    {
                        hQAdminId = c.Guid(nullable: false),
                        personId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.hQAdminId)
                .ForeignKey("dbo.People", t => t.personId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Workplans", t => t.workplanId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectImplementingOffices",
                c => new
                    {
                        projectImplementingOfficeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        amrefOfficeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectImplementingOfficeId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.AmrefOffices", t => t.amrefOfficeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.BusinessPlans", t => t.businessPlanId, cascadeDelete: true)
                .ForeignKey("dbo.FocusAreas", t => t.focusAreaId, cascadeDelete: true);
            
            CreateTable(
                "dbo.CourseAttributeTypes",
                c => new
                    {
                        courseAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseAttributeTypeId);
            
            CreateTable(
                "dbo.CourseUnitTypes",
                c => new
                    {
                        courseUnitTypeId = c.Guid(nullable: false),
                        courseUnitTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseUnitTypeId);
            
            CreateTable(
                "dbo.StudentAttributeTypes",
                c => new
                    {
                        studentAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.studentAttributeTypeId);
            
            CreateTable(
                "dbo.Exams",
                c => new
                    {
                        examId = c.Guid(nullable: false),
                        examName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.examId);
            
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
                "dbo.TutorAttributeTypes",
                c => new
                    {
                        tutorAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.tutorAttributeTypeId);
            
            CreateTable(
                "dbo.Partners",
                c => new
                    {
                        partnerId = c.Guid(nullable: false),
                        partnerName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerId);
            
            CreateTable(
                "dbo.PartnerAttributeTypes",
                c => new
                    {
                        partnerAttributeTypeId = c.Guid(nullable: false),
                        attributeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerAttributeTypeId);
            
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
                .ForeignKey("dbo.Students", t => t.studentId, cascadeDelete: true)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Courses", t => t.courseId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Sponsors", t => t.sponsorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Units", t => t.unitId, cascadeDelete: true)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.CourseUnitRegistrations", t => t.courseUnitRegistrationId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Exams", t => t.examId, cascadeDelete: true);
            
            CreateTable(
                "dbo.CourseSubExams",
                c => new
                    {
                        courseSubExamId = c.Guid(nullable: false),
                        courseExamId = c.Guid(nullable: false),
                        subExamName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.courseSubExamId)
                .ForeignKey("dbo.CourseExams", t => t.courseExamId, cascadeDelete: true);
            
            CreateTable(
                "dbo.CourseExams",
                c => new
                    {
                        courseExamId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        examId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.courseExamId)
                .ForeignKey("dbo.Courses", t => t.courseId, cascadeDelete: true)
                .ForeignKey("dbo.Exams", t => t.examId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Tutors", t => t.tutorId, cascadeDelete: true)
                .ForeignKey("dbo.Subjects", t => t.subjectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Tutors", t => t.tutorId, cascadeDelete: true)
                .ForeignKey("dbo.TutorAttributeTypes", t => t.tutorAttributeTypeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.PartnerApportionments",
                c => new
                    {
                        partnerApportionmentId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                        apportionmentPercentage = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.partnerApportionmentId)
                .ForeignKey("dbo.Partners", t => t.partnerId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Partners", t => t.partnerId, cascadeDelete: true)
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Students", t => t.studentId, cascadeDelete: true)
                .ForeignKey("dbo.StudentAttributeTypes", t => t.studentAttributeTypeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Partners", t => t.partnerId, cascadeDelete: true)
                .ForeignKey("dbo.PartnerAttributeTypes", t => t.partnerAttributeTypeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.CoursePartners",
                c => new
                    {
                        coursePartnerId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        partnerId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.coursePartnerId)
                .ForeignKey("dbo.Courses", t => t.courseId, cascadeDelete: true)
                .ForeignKey("dbo.Partners", t => t.partnerId, cascadeDelete: true);
            
            CreateTable(
                "dbo.CourseUnits",
                c => new
                    {
                        courseUnitId = c.Guid(nullable: false),
                        courseId = c.Guid(nullable: false),
                        unitId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.courseUnitId)
                .ForeignKey("dbo.Courses", t => t.courseId, cascadeDelete: true)
                .ForeignKey("dbo.Units", t => t.unitId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Courses", t => t.courseId, cascadeDelete: true)
                .ForeignKey("dbo.CourseAttributeTypes", t => t.courseAttributeTypeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId, cascadeDelete: true);
            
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
                "dbo.UnitSubjects",
                c => new
                    {
                        unitSubjectId = c.Guid(nullable: false),
                        unitId = c.Guid(nullable: false),
                        subjectId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.unitSubjectId)
                .ForeignKey("dbo.Units", t => t.unitId, cascadeDelete: true)
                .ForeignKey("dbo.Subjects", t => t.subjectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.CourseUnits", t => t.courseUnitId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.ContactTypes", t => t.contactTypeId, cascadeDelete: true)
                .ForeignKey("dbo.Sponsors", t => t.sponsorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.SponsorAttributeTypes", t => t.sponsorAttributeTypeId, cascadeDelete: true)
                .ForeignKey("dbo.Sponsors", t => t.sponsorId, cascadeDelete: true);
            
            CreateTable(
                "dbo.SponsorAttributeTypes",
                c => new
                    {
                        sponsorAttributeTypeId = c.Guid(nullable: false),
                        attributeTyepeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorAttributeTypeId);
            
            CreateTable(
                "dbo.SponsorAddressTypes",
                c => new
                    {
                        sponsorAddressTypeId = c.Guid(nullable: false),
                        addressTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.sponsorAddressTypeId);
            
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
                .ForeignKey("dbo.CourseIntakes", t => t.courseIntakeId, cascadeDelete: true)
                .ForeignKey("dbo.Units", t => t.unitId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Partners", t => t.partnerId, cascadeDelete: true)
                .ForeignKey("dbo.ContactTypes", t => t.contactTypeId, cascadeDelete: true);
            
            CreateTable(
                "dbo.PartnerContactTypes",
                c => new
                    {
                        partnerContactTypeId = c.Guid(nullable: false),
                        partnerContactTypeName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.partnerContactTypeId);
            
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
                .ForeignKey("dbo.Students", t => t.studentId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Students", t => t.studentId, cascadeDelete: true)
                .ForeignKey("dbo.ContactTypes", t => t.contactTypeId, cascadeDelete: true);
            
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
                "dbo.Agencies",
                c => new
                    {
                        agencyId = c.Guid(nullable: false),
                        agencyName = c.String(nullable: false),
                        agencyStatusId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.agencyId)
                .ForeignKey("dbo.AgencyStatus", t => t.agencyStatusId, cascadeDelete: true);
            
            CreateTable(
                "dbo.AgencyStatus",
                c => new
                    {
                        agencyStatusId = c.Guid(nullable: false),
                        agencyStatusName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.agencyStatusId);
            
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
                "dbo.Indicators",
                c => new
                    {
                        indicatorId = c.Guid(nullable: false),
                        indicatorName = c.String(nullable: false),
                        indicatorDescription = c.String(nullable: false),
                        indicatorStatusId = c.Guid(nullable: false),
                        globalUse = c.Boolean(nullable: false),
                        MonthlyTarget_monthlyTargetId = c.Guid(),
                    })
                .PrimaryKey(t => t.indicatorId)
                .ForeignKey("dbo.IndicatorStatus", t => t.indicatorStatusId, cascadeDelete: true)
                .ForeignKey("dbo.MonthlyTargets", t => t.MonthlyTarget_monthlyTargetId);
            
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
                "dbo.IndicatorDisaggregators",
                c => new
                    {
                        indicatorDisaggregatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        disaggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorDisaggregatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true)
                .ForeignKey("dbo.HealthSystemBlocks", t => t.healthSystemBlockId, cascadeDelete: true)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true)
                .ForeignKey("dbo.Agencies", t => t.agencyId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true)
                .ForeignKey("dbo.StrategicDirections", t => t.strategicDirectionId, cascadeDelete: true)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectIndicators",
                c => new
                    {
                        projectIndicatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        indicatorTypeId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectIndicatorId)
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true)
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId, cascadeDelete: true);
            
            CreateTable(
                "dbo.IndicatorAggregators",
                c => new
                    {
                        indicatorAggregatorId = c.Guid(nullable: false),
                        indicatorId = c.Guid(nullable: false),
                        aggregatorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.indicatorAggregatorId)
                .ForeignKey("dbo.Aggregators", t => t.aggregatorId, cascadeDelete: true)
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Organisations", t => t.organisationId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId, cascadeDelete: true)
                .ForeignKey("dbo.Organisations", t => t.organisationId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId, cascadeDelete: true)
                .ForeignKey("dbo.Organisations", t => t.organisationId, cascadeDelete: true);
            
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
                "dbo.FriendOfAmrefExternalContacts",
                c => new
                    {
                        friendOfAmrefExternalContactId = c.Guid(nullable: false),
                        friendOfAmrefId = c.Guid(nullable: false),
                        externalContactName = c.String(),
                        externalContactAddress = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.friendOfAmrefExternalContactId)
                .ForeignKey("dbo.FriendOfAmrefs", t => t.friendOfAmrefId, cascadeDelete: true);
            
            CreateTable(
                "dbo.ProjectIndicatorReportTemplates",
                c => new
                    {
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        projectId = c.Guid(nullable: false),
                        indicatorReportTemplateId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.projectIndicatorReportTemplateId)
                .ForeignKey("dbo.IndicatorReportTemplates", t => t.indicatorReportTemplateId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.IndicatorTypes", t => t.indicatorTypeId, cascadeDelete: true)
                .ForeignKey("dbo.Indicators", t => t.indicatorId, cascadeDelete: true)
                .ForeignKey("dbo.IndicatorReportTemplates", t => t.indicatorReportTemplateId, cascadeDelete: true);
            
            CreateTable(
                "dbo.AnnualTargets",
                c => new
                    {
                        annualTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.annualTargetId)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId, cascadeDelete: true)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId, cascadeDelete: true);
            
            CreateTable(
                "dbo.SemiAnnualTargets",
                c => new
                    {
                        semiAnnualTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        half = c.Int(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.semiAnnualTargetId)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId, cascadeDelete: true)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId, cascadeDelete: true);
            
            CreateTable(
                "dbo.QuarterlyTargets",
                c => new
                    {
                        quarterlyTargetId = c.Guid(nullable: false),
                        projectIndicatorReportTemplateId = c.Guid(nullable: false),
                        fincancialYearId = c.Guid(nullable: false),
                        quarter = c.Int(nullable: false),
                        targetClosed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.quarterlyTargetId)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId, cascadeDelete: true)
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId, cascadeDelete: true);
            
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
                    })
                .PrimaryKey(t => t.monthlyTargetId)
                .ForeignKey("dbo.FinancialYears", t => t.fincancialYearId, cascadeDelete: true)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.AnnualTargets", t => t.AnnualTargetId, cascadeDelete: true)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.SemiAnnualTargets", t => t.semiAnnualTargetId, cascadeDelete: true)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.QuarterlyTargets", t => t.quarterlyTargetId, cascadeDelete: true)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId, cascadeDelete: true);
            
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
                        FinancialYears_fincancialYearId = c.Guid(),
                    })
                .PrimaryKey(t => t.monthlyActualId)
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true)
                .ForeignKey("dbo.FinancialYears", t => t.FinancialYears_fincancialYearId)
                .ForeignKey("dbo.IndicatorDisaggregators", t => t.indicatorDisaggregatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.WeeklyTargets", t => t.weeklyTargetId, cascadeDelete: true)
                .ForeignKey("dbo.Disaggregators", t => t.disaggregatorId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.Projects", t => t.projectId, cascadeDelete: true);
            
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
                .ForeignKey("dbo.ProjectIndicatorReportTemplates", t => t.projectIndicatorReportTemplateId, cascadeDelete: true);
            
            CreateTable(
                "dbo.UserGroupGroupRoles",
                c => new
                    {
                        UserGroup_userGroupId = c.Guid(nullable: false),
                        GroupRole_groupRoleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => new { t.UserGroup_userGroupId, t.GroupRole_groupRoleId })
                .ForeignKey("dbo.UserGroups", t => t.UserGroup_userGroupId, cascadeDelete: true)
                .ForeignKey("dbo.GroupRoles", t => t.GroupRole_groupRoleId, cascadeDelete: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserGroupGroupRoles", "GroupRole_groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.UserGroupGroupRoles", "UserGroup_userGroupId", "dbo.UserGroups");
            DropForeignKey("dbo.Targets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.IndicatorValues", "projectId", "dbo.Projects");
            DropForeignKey("dbo.WeeklyActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.WeeklyActuals", "weeklyTargetId", "dbo.WeeklyTargets");
            DropForeignKey("dbo.MonthlyActuals", "indicatorDisaggregatorId", "dbo.IndicatorDisaggregators");
            DropForeignKey("dbo.MonthlyActuals", "FinancialYears_fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.MonthlyActuals", "projectId", "dbo.Projects");
            DropForeignKey("dbo.QuarterlyActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.QuarterlyActuals", "quarterlyTargetId", "dbo.QuarterlyTargets");
            DropForeignKey("dbo.SemiAnnualActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.SemiAnnualActuals", "semiAnnualTargetId", "dbo.SemiAnnualTargets");
            DropForeignKey("dbo.AnnualActuals", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.AnnualActuals", "AnnualTargetId", "dbo.AnnualTargets");
            DropForeignKey("dbo.WeeklyTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.MonthlyTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.MonthlyTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.QuarterlyTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.QuarterlyTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.SemiAnnualTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.SemiAnnualTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.AnnualTargets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.AnnualTargets", "projectIndicatorReportTemplateId", "dbo.ProjectIndicatorReportTemplates");
            DropForeignKey("dbo.ReportTemplateIndicators", "indicatorReportTemplateId", "dbo.IndicatorReportTemplates");
            DropForeignKey("dbo.ReportTemplateIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.ReportTemplateIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.ProjectIndicatorReportTemplates", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicatorReportTemplates", "indicatorReportTemplateId", "dbo.IndicatorReportTemplates");
            DropForeignKey("dbo.FriendOfAmrefExternalContacts", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.FriendOfAmrefOrganisationContactPersons", "organisationId", "dbo.Organisations");
            DropForeignKey("dbo.FriendOfAmrefOrganisationContactPersons", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.OrganisationActivities", "organisationId", "dbo.Organisations");
            DropForeignKey("dbo.OrganisationActivities", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.OrganisationContacts", "organisationId", "dbo.Organisations");
            DropForeignKey("dbo.IndicatorAggregators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorAggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.ProjectIndicators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.ProjectIndicators", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.ProjectIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorTargets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.StrategicDirectionIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.StrategicDirectionIndicators", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.StrategicDirectionIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorReferences", "agencyId", "dbo.Agencies");
            DropForeignKey("dbo.IndicatorReferences", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.HealthSystemBlockIndicators", "indicatorTypeId", "dbo.IndicatorTypes");
            DropForeignKey("dbo.HealthSystemBlockIndicators", "healthSystemBlockId", "dbo.HealthSystemBlocks");
            DropForeignKey("dbo.HealthSystemBlockIndicators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorAlias", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.IndicatorDisaggregators", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.IndicatorDisaggregators", "indicatorId", "dbo.Indicators");
            DropForeignKey("dbo.Indicators", "MonthlyTarget_monthlyTargetId", "dbo.MonthlyTargets");
            DropForeignKey("dbo.Indicators", "indicatorStatusId", "dbo.IndicatorStatus");
            DropForeignKey("dbo.Agencies", "agencyStatusId", "dbo.AgencyStatus");
            DropForeignKey("dbo.StudentContacts", "contactTypeId", "dbo.ContactTypes");
            DropForeignKey("dbo.StudentContacts", "studentId", "dbo.Students");
            DropForeignKey("dbo.StudentCertificates", "studentId", "dbo.Students");
            DropForeignKey("dbo.PartnerContacts", "contactTypeId", "dbo.ContactTypes");
            DropForeignKey("dbo.PartnerContacts", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.CourseUnitIntakes", "unitId", "dbo.Units");
            DropForeignKey("dbo.CourseUnitIntakes", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.SponsorAttributes", "sponsorId", "dbo.Sponsors");
            DropForeignKey("dbo.SponsorAttributes", "sponsorAttributeTypeId", "dbo.SponsorAttributeTypes");
            DropForeignKey("dbo.SponsorAddresses", "sponsorId", "dbo.Sponsors");
            DropForeignKey("dbo.SponsorAddresses", "contactTypeId", "dbo.ContactTypes");
            DropForeignKey("dbo.FeeItems", "courseUnitId", "dbo.CourseUnits");
            DropForeignKey("dbo.UnitSubjects", "subjectId", "dbo.Subjects");
            DropForeignKey("dbo.UnitSubjects", "unitId", "dbo.Units");
            DropForeignKey("dbo.FrActions", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.CourseAttributes", "courseAttributeTypeId", "dbo.CourseAttributeTypes");
            DropForeignKey("dbo.CourseAttributes", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CourseUnits", "unitId", "dbo.Units");
            DropForeignKey("dbo.CourseUnits", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CoursePartners", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.CoursePartners", "courseId", "dbo.Courses");
            DropForeignKey("dbo.PartnerAttributes", "partnerAttributeTypeId", "dbo.PartnerAttributeTypes");
            DropForeignKey("dbo.PartnerAttributes", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.StudentAttributes", "studentAttributeTypeId", "dbo.StudentAttributeTypes");
            DropForeignKey("dbo.StudentAttributes", "studentId", "dbo.Students");
            DropForeignKey("dbo.CourseIntakePartnerApportionments", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.CourseIntakePartnerApportionments", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.PartnerApportionments", "partnerId", "dbo.Partners");
            DropForeignKey("dbo.TutorAttributes", "tutorAttributeTypeId", "dbo.TutorAttributeTypes");
            DropForeignKey("dbo.TutorAttributes", "tutorId", "dbo.Tutors");
            DropForeignKey("dbo.SubjectTutors", "subjectId", "dbo.Subjects");
            DropForeignKey("dbo.SubjectTutors", "tutorId", "dbo.Tutors");
            DropForeignKey("dbo.CourseExams", "examId", "dbo.Exams");
            DropForeignKey("dbo.CourseExams", "courseId", "dbo.Courses");
            DropForeignKey("dbo.CourseSubExams", "courseExamId", "dbo.CourseExams");
            DropForeignKey("dbo.ExamSeries", "examId", "dbo.Exams");
            DropForeignKey("dbo.StudentCourseInvoices", "courseUnitRegistrationId", "dbo.CourseUnitRegistrations");
            DropForeignKey("dbo.CourseUnitRegistrations", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.CourseUnitRegistrations", "unitId", "dbo.Units");
            DropForeignKey("dbo.StudentCourseSponsors", "sponsorId", "dbo.Sponsors");
            DropForeignKey("dbo.CourseIntakes", "courseId", "dbo.Courses");
            DropForeignKey("dbo.StudentCourseAdmissions", "courseIntakeId", "dbo.CourseIntakes");
            DropForeignKey("dbo.StudentCourseAdmissions", "studentId", "dbo.Students");
            DropForeignKey("dbo.BusinessPlanFocusAreas", "focusAreaId", "dbo.FocusAreas");
            DropForeignKey("dbo.BusinessPlanFocusAreas", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.ProjectImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectImplementingOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.WorkplanNumbers", "workplanId", "dbo.Workplans");
            DropForeignKey("dbo.HQAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.IndicatorManagers", "personId", "dbo.People");
            DropForeignKey("dbo.UserRoles", "personId", "dbo.People");
            DropForeignKey("dbo.UserRoles", "groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.AccountDescriptions", "accountCategoryId", "dbo.AccountCategories");
            DropForeignKey("dbo.FocusAreas", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.Objectives", "focusAreaId", "dbo.FocusAreas");
            DropForeignKey("dbo.BusinessPlanObjectives", "objectiveId", "dbo.Objectives");
            DropForeignKey("dbo.BusinessPlanObjectives", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.Workplans", "activityDescriptionId", "dbo.ActivityDescriptions");
            DropForeignKey("dbo.Workplans", "accountDescriptionId", "dbo.AccountDescriptions");
            DropForeignKey("dbo.Workplans", "businessPlanObjectiveId", "dbo.BusinessPlanObjectives");
            DropForeignKey("dbo.Workplans", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionId", "dbo.ActivityDescriptions");
            DropForeignKey("dbo.ActivityDescriptionCodes", "activityDescriptionCodeTypeId", "dbo.ActivityDescriptionCodeTypes");
            DropForeignKey("dbo.AccountCategoryCodes", "accountCategoryCodeTypeId", "dbo.AccountCategoryCodeTypes");
            DropForeignKey("dbo.AccountCategoryCodes", "accountCategoryId", "dbo.AccountCategories");
            DropForeignKey("dbo.ProjectAchievements", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectAnnualBudgets", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ProjectAnnualBudgets", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectChallenges", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectObjectives", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutcomes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectResearchQuestions", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectInnovations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectOutputs", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectSupportOffices", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProjectStrategicDirections", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectStrategicDirections", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.ProjectPartners", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLocations", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectLocations", "locationId", "dbo.Locations");
            DropForeignKey("dbo.ProjectHeathSystemBlocks", "healthSystemBlockId", "dbo.HealthSystemBlocks");
            DropForeignKey("dbo.ProjectHeathSystemBlocks", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDonors", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDonors", "donorId", "dbo.Donors");
            DropForeignKey("dbo.ProjectDocuments", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProjectDocuments", "categoryId", "dbo.Categories");
            DropForeignKey("dbo.ProjectCountries", "countryId", "dbo.Countries");
            DropForeignKey("dbo.ProjectCountries", "projectId", "dbo.Projects");
            DropForeignKey("dbo.BusinessPlanStrategicDirections", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.BusinessPlanStrategicDirections", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.BusinessPlanHealthSystemBlocks", "healthSystemBlockId", "dbo.HealthSystemBlocks");
            DropForeignKey("dbo.BusinessPlanHealthSystemBlocks", "businessPlanId", "dbo.BusinessPlans");
            DropForeignKey("dbo.ReportTemplateIndicatorAggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.ProposalSupportOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSupportOffices", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalSubmittingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.ProposalSubmittingOffices", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalSubmissions", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalSubmissions", "proposalSubmissionTypeId", "dbo.ProposalSubmissionTypes");
            DropForeignKey("dbo.ProposalStrategicDirections", "strategicDirectionId", "dbo.StrategicDirections");
            DropForeignKey("dbo.ProposalStrategicDirections", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.Disaggregators", "Aggregator_aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.AggregatorDisaggregators", "disaggregatorId", "dbo.Disaggregators");
            DropForeignKey("dbo.AggregatorDisaggregators", "aggregatorId", "dbo.Aggregators");
            DropForeignKey("dbo.ProposalObjectives", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.LocationLevels", "locationTypeId", "dbo.LocationTypes");
            DropForeignKey("dbo.Locations", "locationLevelId", "dbo.LocationLevels");
            DropForeignKey("dbo.Locations", "countryId", "dbo.Countries");
            DropForeignKey("dbo.ProposalLocations", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalLocations", "locationId", "dbo.Locations");
            DropForeignKey("dbo.ProposalImplementingOffices", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalImplementingOffices", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.Donors", "donorCategoryTypeId", "dbo.DonorCategoryTypes");
            DropForeignKey("dbo.ProposalDonors", "donorId", "dbo.Donors");
            DropForeignKey("dbo.ProposalDonors", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.ProposalFeedbacks", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.BusinessPlans", "businessPlanStatusId", "dbo.BusinessPlanStatus");
            DropForeignKey("dbo.FriendOfAmrefs", "friendOfAmrefTypeId", "dbo.FriendOfAmrefTypes");
            DropForeignKey("dbo.FriendOfAmrefs", "countryId", "dbo.Countries");
            DropForeignKey("dbo.FriendOfAmrefs", "personId", "dbo.People");
            DropForeignKey("dbo.FriendOfAmrefContacts", "friendOfAmrefId", "dbo.FriendOfAmrefs");
            DropForeignKey("dbo.ProjectUserGroups", "groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.ProjectUserGroups", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Roles", "GroupRole_groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.Proposals", "personId", "dbo.People");
            DropForeignKey("dbo.Proposals", "proposalStatusId", "dbo.ProposalStatus");
            DropForeignKey("dbo.Proposals", "fincancialYearId", "dbo.FinancialYears");
            DropForeignKey("dbo.ProposalUserGroups", "groupRoleId", "dbo.GroupRoles");
            DropForeignKey("dbo.ProposalUserGroups", "proposalId", "dbo.Proposals");
            DropForeignKey("dbo.Countries", "countryStatusId", "dbo.CountryStatus");
            DropForeignKey("dbo.AmrefOffices", "amrefOfficeTypeId", "dbo.AmrefOfficeTypes");
            DropForeignKey("dbo.AmrefOffices", "countryId", "dbo.Countries");
            DropForeignKey("dbo.CountryAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.CountryAdmins", "amrefOfficeId", "dbo.AmrefOffices");
            DropForeignKey("dbo.SuperAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.Simulators", "personId", "dbo.People");
            DropForeignKey("dbo.Courses", "courseTypeId", "dbo.CourseTypes");
            DropForeignKey("dbo.Courses", "managingUnitId", "dbo.ManagingUnits");
            DropForeignKey("dbo.ProjectLessons", "projectId", "dbo.Projects");
            DropForeignKey("dbo.Projects", "personId", "dbo.People");
            DropForeignKey("dbo.Projects", "projectRecepientTypeId", "dbo.ProjectRecepientTypes");
            DropForeignKey("dbo.Projects", "projectStatusId", "dbo.ProjectStatus");
            DropForeignKey("dbo.ProjectAttributes", "projectAttributeTypeId", "dbo.ProjectAttributeTypes");
            DropForeignKey("dbo.ProjectAttributes", "projectId", "dbo.Projects");
            DropForeignKey("dbo.ProposalManagers", "personId", "dbo.People");
            DropForeignKey("dbo.TrainingAdmins", "personId", "dbo.People");
            DropForeignKey("dbo.ManagementUnitAdmins", "managingUnitId", "dbo.ManagingUnits");
            DropForeignKey("dbo.ManagementUnitAdmins", "personId", "dbo.People");
            DropTable("dbo.UserGroupGroupRoles");
            DropTable("dbo.Targets");
            DropTable("dbo.IndicatorValues");
            DropTable("dbo.WeeklyActuals");
            DropTable("dbo.MonthlyActuals");
            DropTable("dbo.QuarterlyActuals");
            DropTable("dbo.SemiAnnualActuals");
            DropTable("dbo.AnnualActuals");
            DropTable("dbo.WeeklyTargets");
            DropTable("dbo.MonthlyTargets");
            DropTable("dbo.QuarterlyTargets");
            DropTable("dbo.SemiAnnualTargets");
            DropTable("dbo.AnnualTargets");
            DropTable("dbo.ReportTemplateIndicators");
            DropTable("dbo.IndicatorReportTemplates");
            DropTable("dbo.ProjectIndicatorReportTemplates");
            DropTable("dbo.FriendOfAmrefExternalContacts");
            DropTable("dbo.ActivityLogs");
            DropTable("dbo.FriendOfAmrefOrganisationContactPersons");
            DropTable("dbo.OrganisationActivities");
            DropTable("dbo.Organisations");
            DropTable("dbo.OrganisationContacts");
            DropTable("dbo.IndicatorAggregators");
            DropTable("dbo.ProjectIndicators");
            DropTable("dbo.IndicatorTargets");
            DropTable("dbo.StrategicDirectionIndicators");
            DropTable("dbo.IndicatorReferences");
            DropTable("dbo.IndicatorTypes");
            DropTable("dbo.HealthSystemBlockIndicators");
            DropTable("dbo.IndicatorAlias");
            DropTable("dbo.IndicatorDisaggregators");
            DropTable("dbo.IndicatorStatus");
            DropTable("dbo.Indicators");
            DropTable("dbo.DataFrequencies");
            DropTable("dbo.AgencyStatus");
            DropTable("dbo.Agencies");
            DropTable("dbo.StudentContactTypes");
            DropTable("dbo.StudentContacts");
            DropTable("dbo.StudentCertificates");
            DropTable("dbo.PartnerContactTypes");
            DropTable("dbo.PartnerContacts");
            DropTable("dbo.CourseUnitIntakes");
            DropTable("dbo.SponsorAddressTypes");
            DropTable("dbo.SponsorAttributeTypes");
            DropTable("dbo.SponsorAttributes");
            DropTable("dbo.SponsorAddresses");
            DropTable("dbo.FeeItems");
            DropTable("dbo.UnitSubjects");
            DropTable("dbo.ContactTypes");
            DropTable("dbo.FrActions");
            DropTable("dbo.CourseAttributes");
            DropTable("dbo.CourseUnits");
            DropTable("dbo.CoursePartners");
            DropTable("dbo.PartnerAttributes");
            DropTable("dbo.StudentAttributes");
            DropTable("dbo.CourseIntakePartnerApportionments");
            DropTable("dbo.PartnerApportionments");
            DropTable("dbo.TutorAttributes");
            DropTable("dbo.SubjectTutors");
            DropTable("dbo.Subjects");
            DropTable("dbo.CourseExams");
            DropTable("dbo.CourseSubExams");
            DropTable("dbo.ExamSeries");
            DropTable("dbo.StudentCourseInvoices");
            DropTable("dbo.CourseUnitRegistrations");
            DropTable("dbo.StudentCourseSponsors");
            DropTable("dbo.CourseIntakes");
            DropTable("dbo.StudentCourseAdmissions");
            DropTable("dbo.Sponsors");
            DropTable("dbo.PartnerAttributeTypes");
            DropTable("dbo.Partners");
            DropTable("dbo.TutorAttributeTypes");
            DropTable("dbo.Tutors");
            DropTable("dbo.Exams");
            DropTable("dbo.StudentAttributeTypes");
            DropTable("dbo.CourseUnitTypes");
            DropTable("dbo.CourseAttributeTypes");
            DropTable("dbo.BusinessPlanFocusAreas");
            DropTable("dbo.ProjectImplementingOffices");
            DropTable("dbo.WorkplanNumbers");
            DropTable("dbo.HQAdmins");
            DropTable("dbo.IndicatorManagers");
            DropTable("dbo.UserRoles");
            DropTable("dbo.AccountDescriptions");
            DropTable("dbo.FocusAreas");
            DropTable("dbo.Objectives");
            DropTable("dbo.BusinessPlanObjectives");
            DropTable("dbo.Workplans");
            DropTable("dbo.ActivityDescriptionCodeTypes");
            DropTable("dbo.ActivityDescriptionCodes");
            DropTable("dbo.ActivityDescriptions");
            DropTable("dbo.AccountCategoryCodeTypes");
            DropTable("dbo.AccountCategoryCodes");
            DropTable("dbo.AccountCategories");
            DropTable("dbo.ProjectAchievements");
            DropTable("dbo.ProjectAnnualBudgets");
            DropTable("dbo.ProjectChallenges");
            DropTable("dbo.ProjectObjectives");
            DropTable("dbo.ProjectOutcomes");
            DropTable("dbo.ProjectResearchQuestions");
            DropTable("dbo.ProjectInnovations");
            DropTable("dbo.ProjectOutputs");
            DropTable("dbo.ProjectSupportOffices");
            DropTable("dbo.ProjectStrategicDirections");
            DropTable("dbo.ProjectPartners");
            DropTable("dbo.ProjectLocations");
            DropTable("dbo.ProjectHeathSystemBlocks");
            DropTable("dbo.ProjectDonors");
            DropTable("dbo.ProjectDocuments");
            DropTable("dbo.ProjectCountries");
            DropTable("dbo.BusinessPlanStrategicDirections");
            DropTable("dbo.BusinessPlanHealthSystemBlocks");
            DropTable("dbo.ReportTemplateIndicatorAggregators");
            DropTable("dbo.ProposalSupportOffices");
            DropTable("dbo.ProposalSubmittingOffices");
            DropTable("dbo.ProposalSubmissionTypes");
            DropTable("dbo.ProposalSubmissions");
            DropTable("dbo.StrategicDirections");
            DropTable("dbo.ProposalStrategicDirections");
            DropTable("dbo.Disaggregators");
            DropTable("dbo.Aggregators");
            DropTable("dbo.AggregatorDisaggregators");
            DropTable("dbo.ProposalObjectives");
            DropTable("dbo.LocationTypes");
            DropTable("dbo.LocationLevels");
            DropTable("dbo.Locations");
            DropTable("dbo.ProposalLocations");
            DropTable("dbo.ProposalImplementingOffices");
            DropTable("dbo.DonorCategoryTypes");
            DropTable("dbo.Donors");
            DropTable("dbo.ProposalDonors");
            DropTable("dbo.ProposalFeedbacks");
            DropTable("dbo.HealthSystemBlocks");
            DropTable("dbo.BusinessPlanStatus");
            DropTable("dbo.BusinessPlans");
            DropTable("dbo.FriendOfAmrefTypes");
            DropTable("dbo.FriendOfAmrefs");
            DropTable("dbo.FriendOfAmrefContacts");
            DropTable("dbo.ProjectUserGroups");
            DropTable("dbo.Students");
            DropTable("dbo.Units");
            DropTable("dbo.Roles");
            DropTable("dbo.UserGroups");
            DropTable("dbo.GroupRoles");
            DropTable("dbo.ProposalStatus");
            DropTable("dbo.FinancialYears");
            DropTable("dbo.Proposals");
            DropTable("dbo.ProposalUserGroups");
            DropTable("dbo.AmrefOfficeTypes");
            DropTable("dbo.CountryStatus");
            DropTable("dbo.Countries");
            DropTable("dbo.AmrefOffices");
            DropTable("dbo.CountryAdmins");
            DropTable("dbo.SuperAdmins");
            DropTable("dbo.Categories");
            DropTable("dbo.Simulators");
            DropTable("dbo.CourseTypes");
            DropTable("dbo.Courses");
            DropTable("dbo.ProjectLessons");
            DropTable("dbo.ProjectAttributeTypes");
            DropTable("dbo.ProjectRecepientTypes");
            DropTable("dbo.ProjectStatus");
            DropTable("dbo.Projects");
            DropTable("dbo.ProjectAttributes");
            DropTable("dbo.ProposalManagers");
            DropTable("dbo.TrainingAdmins");
            DropTable("dbo.ManagingUnits");
            DropTable("dbo.People");
            DropTable("dbo.ManagementUnitAdmins");
        }
    }
}

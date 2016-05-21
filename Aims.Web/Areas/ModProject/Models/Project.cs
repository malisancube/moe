using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Models;

namespace Aims.Areas.ModProject.Models
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class Project : IEntity
    {
        [Key]
        [Column("projectId")]
        public Guid Id { get; set; }

        [Display(Name="Project Short Title")]
        [Required(ErrorMessage="The Project title is a mandatory field")]
        public String projectShortTitle { get; set; }

        [Display(Name = "Project Long Title")]
        [Required(ErrorMessage = "The Project title is a mandatory field")]
        public String projectLongTitle { get; set; }

        [Display(Name = "Project Status")]
        [Required(ErrorMessage = "The Project Status is a mandatory field")]
        public Guid projectStatusId { get; set; }

        [Display(Name = "Project Recepient Type")]
        [Required(ErrorMessage = "The Project Recepient Type is a mandatory field")]
        public Guid projectRecepientTypeId { get; set; }

       
        [Display(Name = "Lead Person")]
        [Required(ErrorMessage = "Lead Person is a mandatory field")]
        public Guid personId { get; set; }
       
        [Display(Name="Manager's email address")]
        public String managerEmail { get; set; }

        [Display(Name = "Currency Type")]
        [Required(ErrorMessage = "The Currency Type is a mandatory field")]
        public String currencyType { get; set; }

        [Display(Name = "Project Total Budget in US$")]
        [Required(ErrorMessage = "The Project overall budget is a mandatory field")]
        public double totalBudget { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Proposed Start Date")]
        [Required(ErrorMessage = "The Proposed Start Date is a mandatory field")]
        public DateTime startDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Proposed End Date")]
        [Required(ErrorMessage = "The Proposed End Date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name = "Cost Centre")]
        [Required(ErrorMessage = "The Cost centre is a mandatory field")]
        public String costCentre { get; set; }

       
        [Display(Name="Project Description")]
        [Required(ErrorMessage="Project Description is required")]
        public String projectDescription { get; set; }

        [Display(Name = "Project's Goal")]
        [Required(ErrorMessage = "The project's goal is a mandatory field")]
        public String projectGoal { get; set; }

        public bool projectState { get; set; }
      
        public virtual ProjectStatus projectStatuses { get; set; }

        public virtual ProjectRecepientType projectRecepientTypes { get; set; }

        public virtual Person Persons { get; set; }

        public virtual ICollection<ProjectStrategicDirection> ProjectStrategicDirections { get; set; }

        public virtual ICollection<ProjectLocation> ProjectLocations { get; set; }

        public virtual ICollection<ProjectImplementingOffice> ProjectImplementingOffices { get; set; }

        public virtual ICollection<ProjectDonor> ProjectDonors { get; set; }

        public virtual ICollection<ProjectActivity> ProjectActivities { get; set; }

        public virtual ICollection<ProjectAchievement> ProjectAchievements { get; set; }

        public virtual ICollection<ProjectAnnualBudget> ProjectAnnualBudgets { get; set; }

        public virtual ICollection<ProjectAttribute> ProjectAttributes { get; set; }

        public virtual ICollection<ProjectChallenge> ProjectChallenges { get; set; }

        public virtual ICollection<ProjectCountry> ProjectCountries { get; set; }

        public virtual ICollection<ProjectDocument> ProjectDocuments { get; set; }

        public virtual ICollection<ProjectHeathSystemBlock> ProjectHeathSystemBlocks { get; set; }

        public virtual ICollection<ProjectInnovation> ProjectInnovations { get; set; }

        public virtual ICollection<ProjectLesson> ProjectLessons { get; set; }

        public virtual ICollection<ProjectMember> ProjectMembers { get; set; }

        public virtual ICollection<ProjectMilestone> ProjectMilestones { get; set; }

        public virtual ICollection<ProjectObjective> ProjectObjectives { get; set; }

        public virtual ICollection<ProjectOutcome> ProjectOutcomes { get; set; }

        public virtual ICollection<ProjectOutput> ProjectOutputs { get; set; }

        public virtual ICollection<ProjectPartner> ProjectPartners { get; set; }

        public virtual ICollection<ProjectResearchQuestion> ProjectResearchQuestions { get; set; }

        public virtual ICollection<ProjectSubRecepient> ProjectSubRecepients { get; set; }

        public virtual  ICollection<ProjectSupportOffice> ProjectSupportOffices { get; set; }

    

    }

}
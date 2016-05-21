using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModBusinessPlan.Models;


namespace Aims.Areas.ModProposal.Models
{
    public class Proposal : IEntity
    {
        [Key]
        [Column("proposalId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        [Display(Name="Proposal Short Title")]
        [Required(ErrorMessage="The title of the proposal is a mandatory field")]
        public String proposalShortTitle { get; set; }

        [Display(Name = "Proposal Long Title")]
        [Required(ErrorMessage = "The title of the proposal is a mandatory field")]
        public String proposalLongTitle { get; set; }


        [Display(Name="Duration of the project in months")]
        [Required(ErrorMessage="The project duration is a mandatory field")]
        public int projectDuration { get; set; }//duration of the project in months

        [Display(Name="Proposed Budget")]
        [Required(ErrorMessage="The proposed Budget is a mandatory field")]
        [Range(30000, 500000000, ErrorMessage = "Your budget is out of acceptable range")]
        public double proposedBudget { get; set; }

        [Display(Name="Currency Type")]
        public String currencyType { get; set; }

        [Display(Name="Goal")]
        [Required(ErrorMessage="The goal is a mandatory field")]
        public String proposalGoal { get; set; }

        [Display(Name="Proposal Status")]
        [Required(ErrorMessage="The proposal Status is a mandatory field")]
        public Guid proposalStatusId { get; set; }

        [ForeignKey("People")]
        [Display(Name = "AMREF Lead Person")]
        [Required(ErrorMessage = "AMREF Lead Person is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Financial Year is a mandatory field")]
        public Guid? fincancialYearId { get; set; }

        [Display(Name = "Proposal Received")]
        public bool received { get; set; }

        [Display(Name = "Date Received")]
        public DateTime? dateReceived { get; set; }

        [Display(Name = "Received by")]
        public Guid? receivedBy { get; set; }

        [Display(Name ="Is the proposal Closed?")]
        public bool closed { get; set; }

        [ForeignKey("fincancialYearId")]
        public virtual FinancialYear FinancialYears { get; set; }

        [ForeignKey("proposalStatusId")]
         public virtual ProposalStatus ProposalStatuses { get; set; }


        [ForeignKey("personId")]
        public virtual Person People { get; set; }

        [ForeignKey("receivedBy")]
        public virtual Person Receiver { get; set; }
    }
}
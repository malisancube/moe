namespace Aims.Areas.ModProject.ViewModels
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using Models;

    public class ProjectProfileViewModel
    {
        public ProjectProfileViewModel()
        {
            Partners = new List<ProjectPartnerViewModel>();
            Countries = new List<CountryViewModel>();
            Locations = new List<LocationViewModel>();
            CoRecepients = new List<CoRecepientViewModel>();
            ImplementingOffices = new List<ImplementingOfficeViewModel>();
            SupportingOffices = new List<SupportingOfficeViewModel>();
        }


        public Guid ProjectId { get; set; }

        public IList<ProjectPartnerViewModel> Partners { get; set; }

        public IList<CountryViewModel> Countries { get; set; }

        public IList<LocationViewModel> Locations { get; set; }

        public IList<CoRecepientViewModel> CoRecepients { get; set; }

        public IList<ImplementingOfficeViewModel> ImplementingOffices { get; set; }

        public IList<SupportingOfficeViewModel> SupportingOffices { get; set; }

        public IList<ProjectObjectiveViewModel> ProjectObjectives;

    }

    public class ProjectObjectiveViewModel
    {
        public string Name { get; set; }
    }

    public class SupportingOfficeViewModel
    {
        public string Name { get; set; }

        public string Type { get; set; }
    }

    public class ImplementingOfficeViewModel
    {
        public string Name { get; set; }

        public string Type { get; set; }
    }

    public class CoRecepientViewModel
    {
        public string Name { get; set; }

        public string Type { get; set; }

        public string AmountReceived { get; set; }
    }

    public class LocationViewModel
    {
        public string Name { get; set; }

        public string Type { get; set; }
    }

    public class CountryViewModel
    {
        public string Name { get; set; }
    }

    public class ProjectPartnerViewModel
    {
        public string Name { get; set; }

        public string Type { get; set; }
    }
}
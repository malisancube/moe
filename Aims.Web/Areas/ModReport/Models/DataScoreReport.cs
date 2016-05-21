using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.ViewModel;

namespace Aims.Areas.ModReport.Models
{
    public class DataScoreReport
    {
       private AimsDataContext db = new AimsDataContext();
       public ActivityLog al { get; set; }
       public List<ItemScore> itemScore{get; set;}
       public List<ItemScore> projectProfileScore { get; set; }
       public List<ItemScore> projectAggregateScoreList { get; set; } 
       public List<ItemScore> emptyProjectProfileItems { get; set; }
       public List<ItemScore> countryProjectProfileScore { get; set; }
       public List<ItemScore> strategicDirectionProjectProfileScore { get; set; }
       public List<ItemScore> countryProjectAggregate { get; set; }
       public List<ItemScore> supportingCountryProjectAggregate { get; set; }
       public List<ItemScore> strategicDirectionProjectAggregate { get; set; }
       public List<ActivityLog> IndividualActivityLog { get; set; }
       public int projectAggregateScore { get; set; }
    
       public ItemScore score(Guid itemId, DateTime transactionDate)
       {
           ItemScore iscore = new ItemScore();
           al = new ActivityLog();
           DateTime activityDate = new DateTime();
           int datedifference;
           activityDate = db.ActivityLogs.Where(a => a.recordId.Equals(itemId)).Max(a => a.activityTime).Date;
           al = db.ActivityLogs.Where(a => a.recordId.Equals(itemId) && a.activityTime.Equals(activityDate)).FirstOrDefault();

           datedifference = (DateTime.Now - activityDate).Days;

           if (datedifference > 90)
           {
               iscore.score = 0;
           }
           if (datedifference >= 60 && datedifference >= 90)
           { 
               iscore.score=1;
           }
           else if(datedifference>30 && datedifference<=60)
           {
               iscore.score = 3;
           }
           else if (datedifference < 30)
           {
               iscore.score = 5;
           }

           iscore.itemName = al.ObjectName;

           return iscore;
       
       }
        public List<ItemScore> getProjectProfileScore(Guid projectId)
       {
           int donors, partners, implementingoffices, supportingoffices, sd, hsb, beneficiaryCountries, locations, 
           objectives, outcomes, outputs, achievements, challenges, innovations, orq, lessons, totalScore, percentScore;
           
            projectProfileScore = new List<ItemScore>();
           
            totalScore = 18;

           donors = db.ProjectDonors.Where(p => p.projectId.Equals(projectId)).Count();
           partners = db.ProjectPartners.Where(p => p.projectId.Equals(projectId)).Count();
           implementingoffices = db.ProjectImplementingOffices.Where(i => i.projectId.Equals(projectId)).Count();
           supportingoffices=db.ProjectSupportOffices.Where(s=>s.projectId.Equals(projectId)).Count();
           sd = db.projectStrategicDirections.Where(p => p.projectId.Equals(projectId)).Count();
           hsb = db.ProjectHeathSystemBlocks.Where(p => p.projectId.Equals(projectId)).Count();
           beneficiaryCountries = db.ProjectCountries.Where(p => p.projectId.Equals(projectId)).Count();
           locations = db.ProjectLocations.Where(p => p.projectId.Equals(projectId)).Count();
           objectives = db.ProjectObjectives.Where(p => p.projectId.Equals(projectId)).Count();
           outcomes = db.ProjectOutcomes.Where(p => p.projectId.Equals(projectId)).Count();
           outputs = db.ProjectOutputs.Where(p => p.projectId.Equals(projectId)).Count();
           achievements = db.ProjectAchievements.Where(p => p.projectId.Equals(projectId)).Count();
           challenges = db.ProjectChallenges.Where(p => p.projectId.Equals(projectId)).Count();
           innovations = db.ProjectInnovations.Where(p => p.projectId.Equals(projectId)).Count();
           orq = db.ProjectResearchQuestions.Where(p => p.projectId.Equals(projectId)).Count();
           lessons = db.ProjectLessons.Where(p => p.projectId.Equals(projectId)).Count();

           if (donors >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Donors";
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
               
           }
           if(partners>=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Partners";
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           if(implementingoffices>1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Implementing Offices";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           if(supportingoffices>=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Supporting Offices";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           if(sd>=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Strategic Directions";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           if(hsb>=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Health system Blocks";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           if(beneficiaryCountries>=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Beneficiary Country";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if(locations >=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Location";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if(objectives >=1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Objectives";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           else if (objectives > 1 && objectives <= 2)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Objectives";

               percentScore = (int)((2 / totalScore) * 100);
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }
           else if (objectives >= 3)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Objectives";

               percentScore = (int)((3 / totalScore) * 100);
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (outcomes >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Outcomes";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (outputs >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Outputs";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (achievements >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Achievements";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (challenges >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Challenges";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (innovations >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Innovations";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (orq >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Operation Research Questions";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

           if (lessons >= 1)
           {
               ItemScore isc = new ItemScore();
               isc.itemName = "Lessons";
               
               percentScore = (int)((1 / totalScore) * 100); 
               isc.score = percentScore;
               projectProfileScore.Add(isc);
           }

          
           return projectProfileScore;
       }

        public List<ItemScore> getEmptyProjectProfileItems(List<ItemScore> itemList)
        {
            emptyProjectProfileItems = new List<ItemScore>();
            foreach (var item in itemList)
            {
                if (item.score.Equals(0))
                {
                    emptyProjectProfileItems.Add(item);
                }
            }

            return emptyProjectProfileItems;
        }

        public int getProjectProfileAggregateScore(List<ItemScore> itemList)
        {
            int projectAggregateScore = new int();
            foreach (var item in itemList)
            {
                projectAggregateScore += item.score;
            }

            return projectAggregateScore;
            
        }

        public List<ItemScore> getProjectProfileaggregateScoreList(List<Project> projects)
        {
            projectAggregateScoreList = new List<ItemScore>();
                
            foreach (var project in projects)
            {
                List<ItemScore> projectScore = new List<ItemScore>();
                ItemScore t = new ItemScore();
                int aggregateScore = new int();
                projectScore = getProjectProfileScore(project.Id);
                aggregateScore = getProjectProfileAggregateScore(projectScore);
                t.itemName = project.projectLongTitle;
                t.score = aggregateScore;
                projectAggregateScoreList.Add(t);
            }
            return projectAggregateScoreList;
        }

        public List<ItemScore> getCountryProjectProfileScore(Guid amrefOfficeId)
        {
            countryProjectProfileScore = new List<ItemScore>();
            List<Project> countryProjects = new List<Project>();

            countryProjects = (from pio in db.ProjectImplementingOffices where pio.amrefOfficeId.Equals(amrefOfficeId) select pio.Projects).ToList();
            List<Project> projects = new List<Project>();
            foreach (var countryProject in countryProjects)
            {
                if (!projects.Contains(countryProject))
                {
                    projects.Add(countryProject);
                }
            }

            countryProjectProfileScore = getProjectProfileaggregateScoreList(projects);
            return countryProjectProfileScore;  
        }

        public List<ItemScore> getStrategicDirectionProjectProfileScore(Guid strategicDirectionId)
        {
            strategicDirectionProjectProfileScore = new List<ItemScore>();
            List<Project> strategicDirectionProjects = new List<Project>();

            strategicDirectionProjects = (from psd in db.projectStrategicDirections where psd.strategicDirectionId.Equals(strategicDirectionId) select psd.Project).ToList();
            List<Project> projects = new List<Project>();
            foreach (var strategicDirectionProject in strategicDirectionProjects)
            {
                if (!projects.Contains(strategicDirectionProject))
                {
                    projects.Add(strategicDirectionProject);
                }
            }

            strategicDirectionProjectProfileScore = getProjectProfileaggregateScoreList(projects);
            return strategicDirectionProjectProfileScore;
        }

        public List<ItemScore> getCountryProjectAggregate()
        {
            List<AmrefOffice> allOffices = new List<AmrefOffice>();
            List<AmrefOffice> offices = new List<AmrefOffice>();

            allOffices = (from o in db.ProjectImplementingOffices select o.AmrefOffices).ToList();
            foreach (var office in allOffices)
            {
                if (!offices.Contains(office))
                {
                    offices.Add(office);
                }
            }

            foreach (var item in offices)
            {
                List<ItemScore> countryProfileScore = new List<ItemScore>();
                ItemScore sc= new ItemScore();
                countryProfileScore = getCountryProjectProfileScore(item.Id);
                sc.itemName = item.amrefOfficeName;
                sc.score = (int)countryProfileScore.Average(c=>c.score);
                countryProjectAggregate.Add(sc);
            }
            
            return countryProjectAggregate;
        }

        public List<ItemScore> getSupportingCountryProjectAggregate()
        {
            List<AmrefOffice> allOffices = new List<AmrefOffice>();
            List<AmrefOffice> offices = new List<AmrefOffice>();

            allOffices = (from o in db.ProjectSupportOffices select o.AmrefOffices).ToList();
            foreach (var office in allOffices)
            {
                if (!offices.Contains(office))
                {
                    offices.Add(office);
                }
            }

            foreach (var item in offices)
            {
                List<ItemScore> countryProfileScore = new List<ItemScore>();
                ItemScore sc = new ItemScore();
                countryProfileScore = getCountryProjectProfileScore(item.Id);
                sc.itemName = item.amrefOfficeName;
                sc.score = (int)countryProfileScore.Average(c => c.score);
                supportingCountryProjectAggregate.Add(sc);
            }

            return supportingCountryProjectAggregate;
        }

        public List<ItemScore> getStrategicDirectionProjectAggregate()
        {
            List<StrategicDirection> allSds = new List<StrategicDirection>();
            List<StrategicDirection> sds = new List<StrategicDirection>();

            allSds = (from o in db.projectStrategicDirections select o.StrategicDirections).ToList();
            foreach (var sd in allSds)
            {
                if (!sds.Contains(sd))
                {
                    sds.Add(sd);
                }
            }

            foreach (var item in sds)
            {
                List<ItemScore> strategicDirectionProfileScore = new List<ItemScore>();
                ItemScore sc = new ItemScore();
                strategicDirectionProfileScore = getStrategicDirectionProjectProfileScore (item.strategicDirectionId);
                sc.itemName = item.strategicDirectionName;
                sc.score = (int)strategicDirectionProfileScore.Average(c => c.score);
                strategicDirectionProjectAggregate.Add(sc);
            }

            return strategicDirectionProjectAggregate;
        }

        public List<ActivityLog> UserActivity(Guid personId)
       {
           UserManager um = new UserManager();
           List<ActivityLog> logs = new List<ActivityLog>();
           IndividualActivityLog = new List<ActivityLog>();
            Person person=new Person();
        logs=db.ActivityLogs.ToList();
        person = db.People.Find(personId);

            foreach(var item in logs)
            {
                Person p = new Person();
                p = um.createPersonFromLogin(item.userIdentity);
                if (p.Id.Equals(personId))
                {
                    IndividualActivityLog.Add(item);
                }
            }
            return IndividualActivityLog;
       }

        public List<ActivityLog> UserActivity(String userIdentity)
        {
            UserManager um = new UserManager();
            List<ActivityLog> logs = new List<ActivityLog>();
            IndividualActivityLog = new List<ActivityLog>();
            IndividualActivityLog = db.ActivityLogs.Where(l => l.userIdentity.Equals(userIdentity)).ToList();
            return IndividualActivityLog;
        }
       
       
    }
}
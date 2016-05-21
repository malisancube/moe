using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModTraining.Models;

namespace Aims.Areas.ModTraining.ViewModels
{
    public class CourseDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public Course course { get; set; }

        public IEnumerable<CourseAttribute> courseAttributes { get; set; }
        public IEnumerable<CourseExam> courseExams { get; set; }
        public IEnumerable<CoursePartner> coursePartners { get; set; }
        public IEnumerable<CourseIntake> courseIntakes { get; set; }
        public IEnumerable<CourseUnit> courseUnits { get; set; }
        public IEnumerable<CourseUnitIntake> courseUnitIntakes { get; set; }
        public IEnumerable<Exam> exams { get; set; }
        public IEnumerable<Partner> partners { get; set; }
        public IEnumerable<CourseUnitType> courseUnitType {get; set; }
        public IEnumerable<CourseAttributeType> courseAttributeTypes { get; set; }
     //   public IEnumerable<CourseUnitIntake> courseUnitIntakes { get; set; }


        public IEnumerable<CourseAttributeType> getCourseAttributeType()
        {
            courseAttributeTypes = db.CourseAttributeTypes.ToList();

            return courseAttributeTypes.Distinct();
        }


        public IEnumerable<CourseUnitType> getcourseUnitType()
        {
            courseUnitType = db.CourseUnitTypes.ToList();

            return courseUnitType;
        
        }

        public IEnumerable<Partner> getPartners()
        {
            partners = db.Partners.ToList();
            return partners;
        }
        public IEnumerable<Exam> getExams()
        {
            exams = db.Exams.ToList();

            return exams;
        }


        public Course getCourseById(Guid courseId)
        {
            course = db.Courses.Find(courseId);
            return course;
        }

        public IEnumerable<CourseUnit> getCourseUnitsById(Guid courseId)
        {
            courseUnits = (from cu in db.CourseUnits where cu.courseId.Equals(courseId) select cu).ToList();
            return courseUnits;
        }

        public IEnumerable<CourseAttribute> getCourseAttributesById(Guid courseId)
        {
            courseAttributes = (from ca in db.CourseAttributes where ca.courseId.Equals(courseId) select ca).ToList();
            return courseAttributes;
        }

        public IEnumerable<CourseExam> getCourseExamsById(Guid courseId)
        {
            courseExams = (from ce in db.CourseExams where ce.courseId.Equals(courseId) select ce).ToList();
            return courseExams;

        }
        public IEnumerable<CourseIntake> getCourseIntakeById(Guid courseId)
        {
            courseIntakes = (from ci in db.CourseIntakes where ci.courseId.Equals(courseId) select ci).ToList();
            return courseIntakes;
            
        }
        public IEnumerable<CoursePartner> getCoursePartnerById(Guid courseId)
        {
            coursePartners = (from cp in db.CoursePartners where cp.courseId.Equals(courseId) select cp).ToList();
            return coursePartners;
        }
        public IEnumerable<CourseUnitIntake> getUnitIntakesById(Guid courseId)
        {
            courseUnitIntakes = (from cui in db.CourseUnitIntakes where cui.CourseIntakes.courseId.Equals(courseId) select cui).ToList();
            return courseUnitIntakes;
        }
          
        
    }
}
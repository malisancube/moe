using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModTraining.Models;

namespace Aims.Areas.ModTraining.ViewModels
{
    public class TutorDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public Tutor tutor { get; set; }
        public IEnumerable<TutorAttribute> tutorAttributes { get; set; }
        public IEnumerable<SubjectTutor> subjectTutors { get; set; }

        public Tutor getTutorById(Guid tutorId)
        {
            tutor = db.Tutors.Find(tutorId);
            return tutor;
        }

        public IEnumerable<TutorAttribute> getTutorAttributeById(Guid tutorId)
        {
            tutorAttributes = (from ta in db.TutorAttributes where ta.tutorId.Equals(tutorId) select ta).ToList();
            return tutorAttributes;
        }
        public IEnumerable<SubjectTutor> getSubjectTutorById(Guid tutorId)
        {
            subjectTutors = (from st in db.SubjectTutors where st.tutorId.Equals(tutorId) select st).ToList();
            return subjectTutors;
        }
        
    }
}
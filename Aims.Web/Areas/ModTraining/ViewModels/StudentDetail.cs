using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModTraining.Models;

namespace Aims.Areas.ModTraining.ViewModels
{
    public class StudentDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public Student student { get; set; }
        public IEnumerable<StudentAttribute> studentAttributes { get; set; }
        public IEnumerable<StudentCourseAdmission> studentCourseAdmissions { get; set; }
        public IEnumerable<StudentCertificate> studentCertificates { get; set; }
        public IEnumerable<StudentAttributeType> studentAttributeTypes { get; set; }
        //public IEnumerable<StudentExamScore> studentExamScores { get; set; }
        public IEnumerable<CourseUnitRegistration> courseUnitRegistations { get; set; }
        public IEnumerable<StudentContact> studentContacts { get; set; }

        public Student getStudentById(Guid studentId)
        {
            student = db.Students.Find(studentId);
            return student;

        }
        public IEnumerable<StudentContact> getStudentContactsById(Guid studentId)
        {
            studentContacts = db.StudentContacts.Where(st => st.studentId == studentId).ToList();
            return studentContacts;
        }
        public IEnumerable<StudentAttribute> getStudentAttributeById(Guid studentId)
        {
            studentAttributes = (from sa in db.StudentAttributes where sa.studentId.Equals(studentId) select sa).ToList();
            return studentAttributes;

        }

        public IEnumerable<StudentAttributeType> getStudentAttributeType()
        {
            studentAttributeTypes=(from sat in db.StudentAttributeTypes select sat).ToList();

            return studentAttributeTypes;
        }
        public IEnumerable<StudentCourseAdmission> getStudentCourseAdmissionById(Guid studentId)
        {
            studentCourseAdmissions = (from sca in db.StudentCourseAdmissions where sca.studentId.Equals(studentId) select sca).ToList();
            return studentCourseAdmissions;
        }
        public IEnumerable<StudentCertificate> getCertificateById(Guid studentId)
        {
            studentCertificates = (from sc in db.StudentCertificates where sc.studentId.Equals(studentId) select sc).ToList();
            return studentCertificates;
        }
        //public IEnumerable<CourseUnitRegistration> getUnitRegistrationById(Guid studentId)
        //{
        //    courseUnitRegistations = (from cu in db.CourseUnitRegistrations where cu.studentId.Equals(studentId) select cu).ToList();
        //    return courseUnitRegistations;
        //}
       

    }
}
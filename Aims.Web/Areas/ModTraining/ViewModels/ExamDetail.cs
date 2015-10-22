namespace Aims.Areas.ModTraining.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using Models;

    public class ExamDetail
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public Exam exam { get; set; }
        public IEnumerable<ExamSeries> examSeries { get; set; }
        public IEnumerable<CourseExam> courseExams { get; set; }

        public Exam getExam(Guid examId)
        {
            exam = db.Exams.Find(examId);
            return exam;
        }

        public IEnumerable<ExamSeries> getExamSeries(Guid examId)
        {
            examSeries = db.ExamSeries.Where(e => e.examId == examId).OrderBy(e => e.startDate).ToList();
            return examSeries;
        }

        public IEnumerable<CourseExam> getCourseExams(Guid examId)
        {
            courseExams = db.CourseExams.Where(e => e.examId == examId).OrderBy(e => e.Courses.courseName).ToList();

            return courseExams;
        }
    }
}
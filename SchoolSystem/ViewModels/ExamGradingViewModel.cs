using System.Collections.Generic;

namespace SchoolSystem.ViewModels
{
    public class ExamGradingViewModel
    {
        public int ExamId { get; set; }
        public string ExamTitle { get; set; }
        public string SubjectName { get; set; }
        public string ClassroomName { get; set; }
        public int MaxScore { get; set; }

        public List<StudentGradeItem> StudentGrades { get; set; } = new List<StudentGradeItem>();
    }

    public class StudentGradeItem
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double Score { get; set; }
        public string Feedback { get; set; }
        public bool IsGradedBefore { get; set; } 
    }
}
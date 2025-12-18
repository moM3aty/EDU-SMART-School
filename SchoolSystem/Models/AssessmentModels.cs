using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    // بنك الأسئلة
    public class Question
    {
        public int Id { get; set; }
        [Required]
        public string Text { get; set; } // نص السؤال
        public string Type { get; set; } // MultipleChoice, TrueFalse
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int Marks { get; set; }
        public List<QuestionOption> Options { get; set; }
    }

    public class QuestionOption
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public string Text { get; set; }
        public bool IsCorrect { get; set; }
    }

    // إجابات الطالب في الاختبار الأونلاين
    public class StudentExamAnswer
    {
        public int Id { get; set; }
        public int ExamResultId { get; set; } // ربط بنتيجة الامتحان
        public int QuestionId { get; set; }
        public int? SelectedOptionId { get; set; }
        public bool IsCorrect { get; set; }
    }
}
using System;
using System.Collections.Generic;

namespace SchoolSystem.ViewModels
{
    public class ClassAttendanceViewModel
    {
        public int ClassroomId { get; set; }
        public string ClassroomName { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public List<StudentAttendanceItem> Students { get; set; } = new List<StudentAttendanceItem>();
    }

    public class StudentAttendanceItem
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public bool IsPresent { get; set; } = true; // الافتراضي حاضر
        public string Remarks { get; set; }
    }
}
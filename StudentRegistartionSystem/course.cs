using System;

namespace StudentRegistrationSystem
{
    public class Course
    {
        // Private fields
        private string courseCode;
        private string courseName;
        private int credits;

        // Public properties
        public string CourseCode
        {
            get { return courseCode; }
            set { courseCode = value; }
        }

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        public int Credits
        {
            get { return credits; }
            set { credits = value; }
        }

        // Course constructor
        public Course(string code, string name, int credit)
        {
            courseCode = code;
            courseName = name;
            credits = credit;
        }

        // Show course information
        public void DisplayCourseInfo()
        {
            Console.WriteLine("Course Code: " + courseCode);
            Console.WriteLine("Course Name: " + courseName);
            Console.WriteLine("Credits: " + credits);
        }
    }
} 
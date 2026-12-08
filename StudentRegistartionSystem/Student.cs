using System;
using System.Collections.Generic;

namespace StudentRegistrationSystem
{
    public class Student
    {
        // Private fields
        private int studentID;
        private string studentName;
        private string email;
        private string programName;

        private List<string> registeredCourses = new List<string>();

        // Public properties
        public int StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }

        public string StudentName
        {
            get { return studentName; }
            set { studentName = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string ProgramName
        {
            get { return programName; }
            set { programName = value; }
        }

        public List<string> RegisteredCourses
        {
            get { return registeredCourses; }
        }

        // Student constructor
        public Student(int id, string name, string mail, string program)
        {
            studentID = id;
            studentName = name;
            email = mail;
            programName = program;
        }

        // Enroll student in a course
        public void EnrollInCourse(string code)
        {
            if (registeredCourses.Contains(code) == false)
            {
                registeredCourses.Add(code);
            }
        }

        // Display student information
        public void DisplayStudentInfo()
        {
            Console.WriteLine("Student ID: " + studentID);
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Email: " + email);
            Console.WriteLine("Program: " + programName);
        }
    }
}
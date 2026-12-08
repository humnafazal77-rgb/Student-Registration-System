using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRegistrationSystem
{
    class Program
    {
        // Student Management

        static List<Student> students = new List<Student>();

        // Find a student
        static Student? FindStudent(int id)
        {
            foreach (Student s in students)
            {
                if (s.StudentID == id)
                {
                    return s;
                }
            }

            return null;
        }

        // Register a student
        static void RegisterStudent()
        {
            int id = 0;
            string name = "";
            string email = "";
            string program = "";

            while (true)
            {
                Console.Write("Enter Student ID: ");

                try
                {
                    id = int.Parse(Console.ReadLine() ?? "");
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Enter a valid Student ID.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is out of range.");
                }
            }

            if (FindStudent(id) != null)
            {
                Console.WriteLine("Student ID already exists.");
                return;
            }

            while (name == "")
            {
                Console.Write("Enter Student Name: ");
                name = (Console.ReadLine() ?? "").Trim();

                if (name == "")
                {
                    Console.WriteLine("Enter a valid name.");
                }
            }

            while (email == "")
            {
                Console.Write("Enter Email: ");
                email = (Console.ReadLine() ?? "").Trim();

                if (email == "")
                {
                    Console.WriteLine("Enter a valid email.");
                }
            }

            while (program == "")
            {
                Console.Write("Enter Program: ");
                program = (Console.ReadLine() ?? "").Trim();

                if (program == "")
                {
                    Console.WriteLine("Enter a valid program.");
                }
            }

            Student student = new Student(id, name, email, program);
            students.Add(student);

            Console.WriteLine("Student registered successfully!");
        }

        // Enroll a student
        static void EnrollStudent()
        {
            int id = 0;

            while (true)
            {
                Console.Write("Enter Student ID: ");

                try
                {
                    id = int.Parse(Console.ReadLine() ?? "");
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Enter a valid Student ID.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is out of range.");
                }
            }

            Student? student = FindStudent(id);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.Write("Enter Course Code: ");
            string code = Console.ReadLine() ?? "";

            Course? course = FindCourse(code);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            if (student.RegisteredCourses.Contains(course.CourseCode))
            {
                Console.WriteLine("Student is already enrolled.");
            }
            else
            {
                student.EnrollInCourse(course.CourseCode);

                Console.WriteLine(student.StudentName +
                    " successfully enrolled in " +
                    course.CourseName + "!");
            }
        }

        // Display all students
        static void DisplayAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students have been registered yet.");
                return;
            }

            foreach (Student s in students)
            {
                s.DisplayStudentInfo();

                Console.WriteLine("Registered Courses:");

                if (s.RegisteredCourses.Count == 0)
                {
                    Console.WriteLine("No courses registered.");
                }

                foreach (string code in s.RegisteredCourses)
                {
                    Course? c = FindCourse(code);

                    if (c != null)
                    {
                        Console.WriteLine(c.CourseCode + " - " + c.CourseName);
                    }
                }

                Console.WriteLine("----------------------------------------");
            }
        }

        // Generate student report
        static void GenerateReport()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students have been registered yet.");
                return;
            }

            StringBuilder report = new StringBuilder();

            report.AppendLine("========================================");
            report.AppendLine("STUDENT REGISTRATION REPORT");
            report.AppendLine("========================================");

            foreach (Student s in students)
            {
                report.AppendLine("Student ID: " + s.StudentID);
                report.AppendLine("Name: " + s.StudentName);
                report.AppendLine("Email: " + s.Email);
                report.AppendLine("Program: " + s.ProgramName);

                report.AppendLine();
                report.AppendLine("Registered Courses:");

                if (s.RegisteredCourses.Count == 0)
                {
                    report.AppendLine("No courses registered.");
                }

                foreach (string code in s.RegisteredCourses)
                {
                    Course? c = FindCourse(code);

                    if (c != null)
                    {
                        report.AppendLine("- " + c.CourseCode + " - " + c.CourseName);
                    }
                }

                report.AppendLine("----------------------------------------");
            }

            report.AppendLine("========================================");

            Console.WriteLine(report.ToString());
        }
        static List<Course> courses = new List<Course>();

        static void Main(string[] args)
        {
            string choice = "";

            while (choice != "7")
            {
                Console.WriteLine("========================================");
                Console.WriteLine(" STUDENT REGISTRATION SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine();

                Console.WriteLine("1. Register a Student");
                Console.WriteLine("2. Add a Course");
                Console.WriteLine("3. Enroll Student in a Course");
                Console.WriteLine("4. Display All Students");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("6. Generate Student Registration Report");
                Console.WriteLine("7. Exit");

                Console.WriteLine();
                Console.Write("Enter your choice: ");
                choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    RegisterStudent();
                }
                else if (choice == "2")
                {
                    AddCourse();
                }
                else if (choice == "3")
                {
                    EnrollStudent();
                }
                else if (choice == "4")
                {
                    DisplayAllStudents();
                }
                else if (choice == "5")
                {
                    DisplayAllCourses();
                }
                else if (choice == "6")
                {
                    GenerateReport();
                }
                else if (choice == "7")
                {
                    Console.WriteLine("Thank you for using the Student Registration System!");
                    Console.WriteLine("Goodbye!");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                }
               


                Console.WriteLine();
            }
        }

        // Find a course
        static Course? FindCourse(string code)
        {
            foreach (Course c in courses)
            {
                if (c.CourseCode == code.Trim().ToUpper())
                {
                    return c;
                }
            }

            return null;
        }

        // Add a new course
        static void AddCourse()
        {
            string code = "";
            string name = "";
            int credits = 0;

            while (code == "")
            {
                Console.Write("Enter Course Code: ");
                code = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (code == "")
                {
                    Console.WriteLine("Course code cannot be empty.");
                }
            }

            // Check duplicate course
            if (FindCourse(code) != null)
            {
                Console.WriteLine("Course already exists.");
                return;
            }

            while (name == "")
            {
                Console.Write("Enter Course Name: ");
                name = (Console.ReadLine() ?? "").Trim();

                if (name == "")
                {
                    Console.WriteLine("Course name cannot be empty.");
                }
            }

            // Check credits
            while (credits < 1 || credits > 6)
            {
                Console.Write("Enter Credits: ");

                try
                {
                    credits = int.Parse(Console.ReadLine() ?? "");

                    if (credits < 1 || credits > 6)
                    {
                        Console.WriteLine("Credits must be between 1 and 6.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is out of range.");
                }
            }

            Course course = new Course(code, name, credits);
            courses.Add(course);

            Console.WriteLine("Course added successfully!");
        }

        // Display all courses
        static void DisplayAllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses have been added yet.");
            }
            else
            {
                foreach (Course c in courses)
                {
                    c.DisplayCourseInfo();
                    Console.WriteLine("----------------------------------------");
                }
            }
        }
    }
}

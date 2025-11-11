// the grade tracker class.  holds a student array, and a hard coded count of the number of grades to be collected

using CIS207.Input;                                                                         // get access to the input handling

namespace CIS207.Project8StudentGradeTracker
{
    public class GradeTracker
    {
        int gradeCount = 3;                                                                 // the number of grades to be collected
        private Student[] students;                                                         // the array of students


        public void CollectInput()                                                          // method to get input for the students array
        {
            int studentCount = GetInput.AsInt("How many students?", 0, 100);                // get the number of students
            students = new Student[studentCount];                                           // initialize the array with that count


            for (int i = 0; i < students.Length; i++)                                       // loop through students
            {
                students[i] = new Student(
                                        GetInput.AsString("Enter student name"),            // get input for name
                                        GetGradeInputs(new double[gradeCount])              // get input for grades
                                        );                                                  // create student with the inputs
            }
        }

        private double[] GetGradeInputs(double[] grades)                                    // method to handle the loop for getting grade inputs
        {
            for (int i = 0; i < grades.Length; i++)                                         // loop through each grade
            { grades[i] = GetInput.AsDouble($"Enter grade #{i + 1}", 0, 100); }             // get grade input
            return grades;                                                                  // return grades array
        }

        public void PrintReport()                                                           // method to print the results of the inputted values
        {
            PrintHeader("Student Grade Averages");                                          // print header for student averages section
            foreach (Student currentStudent in students)                                    // loop though students
            { PrintStudent(currentStudent); }                                               // print each student

            PrintHeader("Top Student");                                                     // print header for top student section
            PrintStudent(FindTopStudent());                                                 // find top student and print that

            PrintHeader("Lowest Student");                                                  // print header for lowest student section
            PrintStudent(FindLowestStudent());                                              // find lowest student and print that
        }


        private void PrintHeader(string text)                                               // method to print a header with a given string
        {
            int totalWidth = 50;                                                            // the width of the formatted area
            char frameCharacter = '-';                                                      // the frame character
            int frameCount = (totalWidth - text.Length - 2) / 2;                            // find the number of frame characters needed. -2 for spaces around text
            string frame = new string(frameCharacter, Math.Max(0, frameCount));             // make a string of those characters for the padding/frame

            Console.Write($"{frame} {text} {frame}");                                       // print the frame and the given string

            if ((totalWidth - text.Length) % 2 != 0)                                        // if the frame counts aren't even
            { Console.Write(frameCharacter); }                                              // add an extra frame character

            Console.WriteLine();                                                            // carriage return
        }

        private void PrintStudent(Student student)                                          // method to print info for a given student
        {
            Console.WriteLine($"{student.GetName()}{":",30} {student.GetAverage(),5:F2}");  // print formatted string of name and average
        }

        public Student FindTopStudent()                                                     // method to return the student with the top average
        {
            Student topStudent = students[0];                                               // initialize tracker for the top student
            double topAverage = topStudent.GetAverage();                                    // initialize tracker for the top average

            for (int i = 0; i < students.Length; i++)                                       // loop through each student
            {
                double currentAverage = students[i].GetAverage();                           // get the students average
                if (currentAverage > topAverage)                                            // compare it to the tracker average
                {
                    topAverage = currentAverage;                                            // if better, store the current average in the tracker
                    topStudent = students[i];                                               // store the current student in the tracker
                }
            }
            return topStudent;                                                              // return the student in the tracker at the end of the loop
        }

        public Student FindLowestStudent()                                                  // method to return the student with the lowest average
        {
            Student lowestStudent = students[0];                                            // initialize tracker for the lowest student
            double lowestAverage = lowestStudent.GetAverage();                              // initialize tracker for the lowest average

            for (int i = 0; i < students.Length; i++)                                       // loop through each student
            {
                double currentAverage = students[i].GetAverage();                           // get the students average
                if (currentAverage < lowestAverage)                                         // compare it to the tracker average
                {
                    lowestAverage = currentAverage;                                         // if better, store the current average in the tracker
                    lowestStudent = students[i];                                            // store the current student in the tracker
                }
            }
            return lowestStudent;                                                           // return the student in the tracker at the end of the loop
        }
    }
}
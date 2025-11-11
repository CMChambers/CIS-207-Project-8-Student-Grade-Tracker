// Projects 8: Student Grade Tracker (Arrays and Objects)
// Author: Chad Chambers
// Date: 11 Nov 2025
// Description: a simple cli app to take in an inputted number of student names and 3 grades each
//              and then show the an average for each student plus the top and bottom averages.
//              this version uses a student object and a grade tracker object

namespace CIS207.Project8StudentGradeTracker
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            GradeTracker gradeTracker = new GradeTracker();     // create grade tracker object
            gradeTracker.CollectInput();                        // collect the input for the grade tracker
            gradeTracker.PrintReport();                         // print the report of those inputs
        }

    }
}

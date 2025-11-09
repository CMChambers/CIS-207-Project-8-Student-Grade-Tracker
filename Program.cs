using CIS207.Project8StudentGradeTracker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIS_207_Project_8_Student_Grade_Tracker
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            GradeTracker gradeTracker = new GradeTracker();
            gradeTracker.CollectInput();
            gradeTracker.PrintReport();
            gradeTracker.FindTopStudent();
            gradeTracker.FindLowestStudent();

        }

    }
}

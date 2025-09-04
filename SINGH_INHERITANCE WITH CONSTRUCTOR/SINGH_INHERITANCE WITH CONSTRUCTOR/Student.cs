using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_INHERITANCE_WITH_CONSTRUCTOR
{
    class Student // Base class
    {
        // Fields for Student Base class
        public string name;
        public string program;

        // Constructor
        public Student(string aName, string aProgram)
        {
            name = aName;
            program = aProgram;
        }

        // Method to display text head
        public void DisplayStudType()
        {
            Console.WriteLine("\n---------- Student Information ---------- \n");
        }
        // Method to display for Student Base class
        public void BasicInfo()
        {
            Console.WriteLine($"      Name: {name} \n      Program: {program}");
        }
    }
    class RegularStudent : Student // Derived class
    {
        // Properties for Regular Student Derived class
        public string section;

        public RegularStudent(string aName, string aProgram, string aSection) : base(aName, aProgram)
        {
            section = aSection;
        }

        // Method to display text head
        public void DisplayRegStudType()
        {
            Console.WriteLine("\n------- Regular Student Information ------- \n");
        }
        // Method to display for Regular Student Derived class
        public void SectionEnrolled()
        {
            DisplayRegStudType(); // Call method to display text head
            BasicInfo(); // Call method to display student information
            Console.WriteLine($"      Section: {section}");
        }
    }
    class IrregularStudent : Student // Derived class
    {
        // Properties for Irregular Student Derived class
        public int unitsEnrolled;

        public IrregularStudent(string aName, string aProgram, int aUnitsEnrolled) : base(aName, aProgram)
        {
            unitsEnrolled = aUnitsEnrolled;
        }

        // Method to display text head
        public void DisplayIrregStudType()
        {
            Console.WriteLine("\n------- Irregular Student Information ------- \n");
        }
        // Method to display for Irregular Student Derived class
        public void EnrolledSemUnits()
        {
            DisplayIrregStudType(); 
            BasicInfo();
            Console.WriteLine($"      Units Enrolled: {unitsEnrolled} ");
        }
    }
}
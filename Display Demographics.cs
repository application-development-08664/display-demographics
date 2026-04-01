using System;

namespace DemographicsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Declare variables
            string studentID;
            string fullName;
            string nickName;
            string gender;
            string yearLevel;
            string homeLocation;
            string course;
            string mobileNo;
            string personalEmail;

            // 2. Assign values
            studentID = "202310001";
            fullName = "John Michael Reyes";
            nickName = "Mike";
            gender = "Male";
            yearLevel = "3rd Year";
            homeLocation = "123 St. Greenfield, Metro City";
            course = "Bachelor of Science in Information Technology";
            mobileNo = "+639123456789";
            personalEmail = "mike.reyes@example.com";

            // 3. Display output
            Console.WriteLine("Demographics Program by [Your Name]\n");

            Console.WriteLine("Student ID     : " + studentID);
            Console.WriteLine("Full Name      : " + fullName);
            Console.WriteLine("Nick Name      : " + nickName);
            Console.WriteLine("Gender         : " + gender);
            Console.WriteLine("Year Level     : " + yearLevel);
            Console.WriteLine("Home Location  : " + homeLocation);
            Console.WriteLine("Course         : " + course);
            Console.WriteLine("Mobile No.     : " + mobileNo);
            Console.WriteLine("Personal Email : " + personalEmail);

            Console.ReadKey();
        }
    }
}

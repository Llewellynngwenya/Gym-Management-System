using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_System
{
    internal class Member
    {
        private int memberID;
        private string phoneNumber;
        private DateTime membershipStartDate;
        private DateTime membershipEndDate;
        private string firstName, lastName, dateOfBirth, gender, address, trainingProgram;

        public Member()
        {
        }

        public Member(int memberID, string firstName, string lastName, string dateOfBirth, string gender, string phoneNumber, string address, string trainingProgram, DateTime membershipStartDate, DateTime membershipEndDate)
        {
            this.MemberID = memberID;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.DateOfBirth = dateOfBirth;
            this.Gender = gender;
            this.PhoneNumber = phoneNumber;
            this.Address = address;
            this.TrainingProgram = trainingProgram;
            this.MembershipStartDate = membershipStartDate;
            this.MembershipEndDate = membershipEndDate;
        }

        public int MemberID { get => memberID; set => memberID = value; }
        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public string DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }
        public string Gender { get => gender; set => gender = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public string Address { get => address; set => address = value; }
        public string TrainingProgram { get => trainingProgram; set => trainingProgram = value; }
        public DateTime MembershipStartDate { get => membershipStartDate; set => membershipStartDate = value; }
        public DateTime MembershipEndDate { get => membershipEndDate; set => membershipEndDate = value; }
    }
}

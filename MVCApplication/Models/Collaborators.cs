namespace MVCApplication.Models
{
    public class Collaborators
    {
        // Properties 
        public string firstName { get; set; } = string.Empty;
        public string middleName { get; set; } = string.Empty;
        public string lastName { get; set; } = string.Empty;
        public string fullName { get; set; } = string.Empty;
        public string studentId { get; set; } = string.Empty;
        public string address { get; set; } = string.Empty;
        public string school { get; set; } = string.Empty;



        public Collaborators(string firstName,
            string middleName,
            string lastName,
            string studentId,
            string address,
            string school)
        {
            this.firstName = firstName;
            this.middleName = middleName;
            this.lastName = lastName;
            this.fullName = $"{firstName} {middleName} {lastName}";
            this.studentId = studentId;
            this.address = address;
            this.school = school;
        }

        public Collaborators(
            string firstName,
            string middleName,
            string lastName)
            {
                this.firstName = firstName;
                this.middleName = middleName;
                this.lastName = lastName;
                this.fullName = $"{firstName} {middleName} {lastName}";
        }
    }
}

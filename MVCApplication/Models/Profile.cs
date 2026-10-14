namespace MVCApplication.Models
{
    public class Profile
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get
            {
                return this.FirstName + " " + this.MiddleName + " " + this.LastName;
            }
        }
        public string Birthday { get; set; }
        public string SchoolName { get; set; }
        public string Occupation { get; set; }
        public string Address { get; set; }
    }
        
}

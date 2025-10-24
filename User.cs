namespace Service_Practice
{
    public class User //User klasi
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public User(int id, string name, string email)
        {
            ID = id;
            Name = name;
            Email = email;
        }
    }
}

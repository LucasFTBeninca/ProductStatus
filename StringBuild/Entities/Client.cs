namespace Course.Entities
{
    internal class Client
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime BirhDate { get; set; }

        public Client() { }

        public Client(string name, string email, DateTime birhDate)
        {
            Name = name;
            Email = email;
            BirhDate = birhDate;
        }

        public override string ToString()
        {
            return Name
                + ", ("
                + BirhDate.ToString("dd/MM/yyyy")
                + ") - "
                + Email;
        }

    }
}

namespace webapi.Models
{
    public class User
    {
        public User(string name, int age)
        {
            this.Id = Guid.NewGuid().ToString("N");
            this.Name = name;
            this.Age = age;
        }

        public string Id { get; }

        public string Name { get; }

        public int Age { get; }
    }
}

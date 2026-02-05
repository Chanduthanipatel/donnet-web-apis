namespace WebApi.Models
{
    public class Customer
    {
        public int Id { get; set; }                 // primary key
        public string Name { get; set; } = "";      // required
        public string Email { get; set; } = "";     // required
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

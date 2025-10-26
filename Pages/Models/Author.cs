namespace Pop_Raluca_Alexandra_Lab2.Pages.Models
{
    public class Author
    {
        public int ID { get; set; } // Cheie primară
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}

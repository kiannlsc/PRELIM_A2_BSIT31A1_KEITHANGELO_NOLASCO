namespace PRELIM_A2_BSIT31A1_KEITHANGELO_NOLASCO.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } 
        public bool IsBorrowed { get; set; }
    }
}

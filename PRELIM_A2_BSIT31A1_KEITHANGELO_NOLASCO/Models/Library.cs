using System.Collections.Generic;

namespace PRELIM_A2_BSIT31A1_KEITHANGELO_NOLASCO.Models
{
    public class Library
    {
        public string Location { get; set; }

        public List<Book> ListOfBooks { get; set; } = new List<Book>();
    }
}

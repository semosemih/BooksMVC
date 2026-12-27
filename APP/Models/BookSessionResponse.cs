using System.ComponentModel;

namespace APP.Models
{
    public class BookSessionResponse
    {
        public int AuthenticatedUserId { get; set; }

        public int BookId { get; set; }

        [DisplayName("Book Name")]
        public string BookName { get; set; }

        public decimal Price { get; set; }

        [DisplayName("Price")]
        public string PriceText { get; set; }
    }
}

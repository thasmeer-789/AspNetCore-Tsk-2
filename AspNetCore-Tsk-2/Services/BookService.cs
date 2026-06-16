using AspNetCore_Tsk_2.Model;
namespace AspNetCore_Tsk_2.Services
{
    public class BookService : IBookService
    {
        private static List<Book> library = new List<Book>()
        {
            new Book{ Id = 1, Name = "boruto", Price=394},
            new Book{ Id = 2, Name = "one punch man", Price=344},
            new Book{ Id = 3, Name = "One Piece", Price=764},
        };

        public List<Book> GetAll()
        {
            return library;

        }

        public Book ? GetById(int id)
        {
            return library.FirstOrDefault(n => n.Id == id);
        }

        public Book Add(Book books)
        {
            library.Add(books);

            return books;
        }

        public bool Update(int id, Book books)
        {
            var existing = library.FirstOrDefault(n => n.Id == id);

            if (existing == null)
            {
                return false;

            }
                existing.Name = books.Name;
                existing.Price = books.Price;

                return true;
        }

        public bool Delete(int id)
        {
            var books = library.FirstOrDefault(n => n.Id == id);

            if(books == null)
            {
                return false;
            }
            library.Remove(books);

            return true; 
        }

    }
}

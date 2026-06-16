using AspNetCore_Tsk_2.Model;
namespace AspNetCore_Tsk_2.Services
{
    public interface IBookService
    {
        List<Book> GetAll();

        Book? GetById(int id);

        Book Add(Book books);

        bool Update(int id, Book books);

        bool Delete(int id);
    }
}

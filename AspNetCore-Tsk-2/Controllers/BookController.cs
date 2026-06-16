using Microsoft.AspNetCore.Mvc;
using AspNetCore_Tsk_2.Model;
using AspNetCore_Tsk_2.Services;
namespace AspNetCore_Tsk_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;

        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_bookService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var book = _bookService.GetById(id);

            if(book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Add(Book book)
        {
            var added = _bookService.Add(book);

            return Ok(added);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id , Book book)
        {
            var updated = _bookService.Update(id, book);

            if (!updated)
            {
                return NotFound();
            }
            return Ok("Book Updated");
        }

        [HttpDelete("{Id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _bookService.Delete(id);

            if (!deleted)
            {
                return NotFound();
            }
            return Ok("Book Removed");
        }

    }
}

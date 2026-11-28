using Library.BLL.Models;
using Library.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Library.BLL.Interfaces
{
    public interface IBookService
    {
        Task<Result<PaginatedList<Book>>> GetAllAsync(int pageIndex, int pageSize);
        Task<Result<Book>> GetByIdAsync(int id);
        Task<Result<Book>> GetWithAuthorAsync(int id);
        Task<Result<Book>> CreateAsync(Book book);
        Task<Result<Book>> UpdateAsync(Book book);
        Task<Result<Book>> DeleteAsync(int id);
    }
}

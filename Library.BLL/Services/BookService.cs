using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Library.BLL.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<Book>> CreateAsync(Book book)
        {
            await _unitOfWork.Books.CreateAsync(book);
            await _unitOfWork.SaveChangesAsync();
            return Result<Book>.Success(book);
        }

        public async Task<Result<Book>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Books.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Book>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var books = await _unitOfWork.Books.GetAllWithAuthorsAsync();
            var paginatedList = PaginatedList<Book>.Create(books, pageIndex, pageSize);
            return Result<PaginatedList<Book>>.Success(paginatedList);
        }

        public async Task<Result<Book>> GetByIdAsync(int id)
        {
            var book = await _unitOfWork.Books.GetAsync(id);

            return book is null ? Result<Book>.Failure("Book is not found.") : Result<Book>.Success(book);
        }

        public async Task<Result<Book>> GetWithAuthorAsync(int id)
        {
            var book = await _unitOfWork.Books.GetWithAuthorAsync(id);

            return book is null ? Result<Book>.Failure("Book is not found.") : Result<Book>.Success(book);
        }

        public async Task<Result<Book>> UpdateAsync(Book book)
        {
            _unitOfWork.Books.Update(book);
            await _unitOfWork.SaveChangesAsync();
            return Result<Book>.Success(book);
        }
    }
}

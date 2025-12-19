using CrudOperation.Data;
using CrudOperation.Model;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace CrudOperation.Service
{
    public class ProductService : ApplicationDbContext
    {
        private readonly ApplicationDbContext _context;
        private readonly StoredProcedureHelper _helper;
        public ProductService(DbContextOptions<ApplicationDbContext> options,StoredProcedureHelper helper) : base(options)
        {
            _context=new ApplicationDbContext(options);
            _helper=helper;
        }
        public async Task productInsert(Product product,int UserId)
        {
            try {
                product.CreatedBy = UserId;
                await _helper.ExecuteStoredProcedureAsync("sp_InsertProduct", product);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task productUpdate(Product product)
        {
            try
            {
                await _helper.ExecuteStoredProcedureAsync("sp_updateProduct", product);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<Product>> GetAllProduct()
        {
            try
            {
                return await _helper.QueryStoredProcedureAsync<Product>("sp_GetAllProduct");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

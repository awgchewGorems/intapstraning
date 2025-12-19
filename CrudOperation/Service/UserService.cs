using CrudOperation.Data;
using CrudOperation.Model;
using Microsoft.EntityFrameworkCore;

namespace CrudOperation.Service
{
    public class UserService : ApplicationDbContext
    {
        private readonly ApplicationDbContext _context;
        public UserService(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            _context = new ApplicationDbContext(options);
        }
        public async Task RegisterUser(User user)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var passwordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
                    user.Password = passwordHash;
                    var userExists=await _context.users.AnyAsync(u=>u.Username==user.Username || u.Email==user.Email);
                    if (userExists) 
                    {
                        throw new Exception("User with the same username or email already exists.");
                    }
                    _context.users.Add(user);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
        public async Task UpdatUser(int id,User UpdateUser)
        {
            using (var transaction=await _context.Database.BeginTransactionAsync())
            {
                try {
                    var user = await _context.users.FindAsync(id);
                    if (user == null)
                    {
                        throw new Exception("User not found.");
                    }
                    user.FullName = UpdateUser.FullName;
                    user.PhoneNumber = UpdateUser.PhoneNumber;
                    user.Username = UpdateUser.Username;
                    _context.users.Update(user);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
           
        }
        public async Task DeleteUser(int id)
        {
            using (var transaction =await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var user = await _context.users.FindAsync(id);
                    if (user == null)
                    {
                        throw new Exception("User not found.");
                    }
                    _context.users.Remove(user);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
        public async Task<User> GetUserAsync(int id)
        {
            var user = await _context.users.FindAsync(id);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            return user;
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.users.ToListAsync();
        }
    }
}

//using Microsoft.EntityFrameworkCore;
//using QuickBookPro.Context;
//using QuickBookPro.Models;

//namespace QuickBookPro.Services
//{
//    public class Repository<T> : IRepository<T> where T : BaseEntity
//    {
//        private readonly QuickBookDbContext _context;
//        private readonly DbSet<T> _dbSet;

//        public Repository(QuickBookDbContext context)
//        {
//            _context = context;
//            _dbSet = _context.Set<T>();
//        }

//        public IEnumerable<T> GetAll()
//        {
//            return _dbSet.ToList();
//        }

//        public T GetById(int id)
//        {
//            return _dbSet.Find(id);
//        }

//        public void Add(T entity)
//        {
//            _dbSet.Add(entity);
//            _context.SaveChanges();
//        }

//        public void Delete(int id)
//        {
//            var entity = GetById(id);
//            if (entity != null)
//            {
//                entity.IsDeleted = true;
//                _context.SaveChanges();
//            }
//        }
//    }
//}

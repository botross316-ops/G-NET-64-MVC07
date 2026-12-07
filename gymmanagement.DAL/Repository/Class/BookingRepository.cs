using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Repository.Class
{

    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        private readonly Dbcontext_gym _dbContext;

        public BookingRepository(Dbcontext_gym dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Booking>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Booking.AsNoTracking().Include(b => b.Member).Where(b => b.SessionId == sessionId).ToListAsync(ct);


    }
}

using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gymmanagement.DAL.Repository.Class
{
    public class MembershipRepository
        : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly Dbcontext_gym _dbContext;

        public MembershipRepository(Dbcontext_gym dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Membership>>
            GetAllMembershipsWithMemberAndPlanAsync(
                Expression<Func<Membership, bool>>? predicate = null,
                CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Membership
                .AsNoTracking()
                .Include(m => m.plan)
                .Include(m => m.Member);

            if (predicate != null)
                query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }
    }
}

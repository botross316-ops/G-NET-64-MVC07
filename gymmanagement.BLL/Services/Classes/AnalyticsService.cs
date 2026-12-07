
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViowModel.AnalyticsViewModel;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;

namespace gymmanagement.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(
            CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var upcomingSessions = await unitOfWork
                .GenericRepository<Session>()
                .CountAsync(s => s.StartDate > now, ct);

            var ongoingSessions = await unitOfWork
                .GenericRepository<Session>()
                .CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct);

            var completedSessions = await unitOfWork
                .GenericRepository<Session>()
                .CountAsync(s => s.EndDate < now, ct);

            var totalMembers = await unitOfWork
                .GenericRepository<Member>()
                .CountAsync(ct: ct);

            var totalTrainers = await unitOfWork
                .GenericRepository<Trainer>()
                .CountAsync(ct: ct);

            var activeMembers = await unitOfWork
                .GenericRepository<Membership>()
                .CountAsync(m => m.EndDate > now, ct);

            return new AnalyticsViewModel
            {
                TotalMembers = totalMembers,
                TotalTrainers = totalTrainers,
                ActiveMembers = activeMembers,
                UpcomingSessions = upcomingSessions,
                OngoingSessions = ongoingSessions,
                CompletedSessions = completedSessions
            };
        }
    }
}

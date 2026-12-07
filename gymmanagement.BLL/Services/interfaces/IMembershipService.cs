
using gymmanagement.BLL.Common;
using gymmanagement.BLL.ViowModel.MembershipViewModels;

namespace gymmanagement.BLL.Services.interfaces
{
    public interface IMembershipService
    {
        Task<Result> CreateMembershipAsync(
            CreateMemberShipViewModel model,
            CancellationToken ct = default);

        Task<Result> DeleteActiveMembershipAsync(
            int memberId,
            CancellationToken ct = default);

        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(
            CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(
            CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(
            CancellationToken ct = default);
    }
}

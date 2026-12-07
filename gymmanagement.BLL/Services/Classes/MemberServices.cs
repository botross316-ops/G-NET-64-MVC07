
using AutoMapper;
using gymmanagement.BLL.Services.AttachmentService;
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViewModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;

namespace gymmanagement.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IAttachmentService attachmentService;

        public MemberServices(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAttachmentService attachmentService)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.attachmentService = attachmentService;
        }

        public IGenericRepository<Member> MemberRepository =>
            unitOfWork.GenericRepository<Member>();

        public async Task<bool> CreateMemberAsync(
            CreateMemberViewModel member,
            CancellationToken ct = default)
        {
            if (member == null || member.PhotoFile == null ||
                member.PhotoFile.Length == 0)
                return false;

            var emailExist = await MemberRepository.AnyAsync(
                m => m.Email == member.Email, ct);

            var phoneExist = await MemberRepository.AnyAsync(
                m => m.Phone == member.Phone, ct);

            if (emailExist || phoneExist)
                return false;

            string? photo;

            await using (var stream = member.PhotoFile.OpenReadStream())
            {
                photo = await attachmentService.UploadAsync(
                    stream,
                    member.PhotoFile.FileName,
                    "MemberPhoto",
                    ct);
            }

            if (string.IsNullOrEmpty(photo))
                return false;

            var memberEntity = mapper.Map<Member>(member);
            memberEntity.Photo = photo;

            MemberRepository.Add(memberEntity);

            var result = await unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }

        public async Task<IEnumerable<MemberViowModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await MemberRepository.GetAllyAsync(ct: ct);

            if (!members.Any())
                return [];

            return members.Select(item => new MemberViowModel
            {
                Id = item.Id,
                Name = item.Name,
                Email = item.Email,
                Gender = item.Gender.ToString(),
                Phone = item.Phone,
                Photo = item.Photo
            });
        }

        public async Task<MemberViowModel?> GetMemberByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await MemberRepository.GetByIdAsync(id, ct);

            if (member == null)
                return null;

            var model = mapper.Map<MemberViowModel>(member);
            var activeMembership =
      await unitOfWork.GenericRepository<Membership>()
      .FirstOrDefaultAsync(
          m => m.MemberId == member.Id &&
               m.EndDate > DateTime.Now,
          tracking: false,
          ct: ct);
            if (activeMembership != null)
            {
                var activePlan =
                    await unitOfWork.GenericRepository<plan>()
                    .GetByIdAsync(activeMembership.PlanId, ct);

                model.PlanName = activePlan?.Name;
                model.MemberShipStartDate =
                    activeMembership.CreateAt.ToString();
                model.MemberShipEndDate =
                    activeMembership.EndDate.ToString();
            }

            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(
            int id,
            CancellationToken ct = default)
        {
            var record =
     await unitOfWork.GenericRepository<HealthRecord>()
     .FirstOrDefaultAsync(
         x => x.MemberId == id,
         tracking: false,
         ct: ct);
            if (record == null)
                return null;

            return mapper.Map<HealthRecordViewModel>(record);
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await MemberRepository.GetByIdAsync(id, ct);

            if (member == null)
                return null;

            return mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(
            int memberId,
            CancellationToken ct)
        {
            var member = await MemberRepository.GetByIdAsync(memberId, ct);

            if (member == null)
                return false;

            var hasBooking =
                await unitOfWork.GenericRepository<Booking>()
                .AnyAsync(
                    b => b.MemberId == memberId &&
                         b.Session.StartDate > DateTime.Now,
                    ct);

            if (hasBooking)
                return false;

            MemberRepository.Delete(member);

            var result = await unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(
            int id,
            MemberToUpdateViewModel model,
            CancellationToken ct)
        {
            var member = await MemberRepository.GetByIdAsync(id, ct);

            if (member == null || model == null)
                return false;

            var emailExist =
                await MemberRepository.AnyAsync(
                    x => x.Email == model.Email && x.Id != id, ct);

            var phoneExist =
                await MemberRepository.AnyAsync(
                    x => x.Phone == model.Phone && x.Id != id, ct);

            if (emailExist || phoneExist)
                return false;

            mapper.Map(model, member);

            member.UpdateAt = DateTime.Now;

            MemberRepository.Update(member);

            var result = await unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }
    }
}

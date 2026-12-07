 
using gymmanagement.BLL.Services;
using gymmanagement.BLL.Services.Classes;
using gymmanagement.BLL.ViowModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly MemberServices _memberServices;
        private object memberServices;

        public MemberController(MemberServices memberServices)
        {
            this._memberServices = memberServices;
        }
        [HttpGet]
        public async Task<IActionResult> Index( CancellationToken ct)
        {

            var Member = await _memberServices.GetAllMembersAsync(ct);


        return View(Member);
        
        }
        #region Create member
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel member, CancellationToken ct)
        {
            foreach (var item in ModelState)
            {
                foreach (var error in item.Value.Errors)
                {
                    Console.WriteLine($"Field: {item.Key} - Error: {error.ErrorMessage}");
                }
            }
            Console.WriteLine(member.PhotoFile == null
    ? "Photo is NULL"
    : "Photo received: " + member.PhotoFile.FileName);


            if (!ModelState.IsValid)
            {
                return View("Create", member);
            }

            var result = await _memberServices.CreateMemberAsync(member, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Email or phone already exists.";
                ModelState.AddModelError(string.Empty, "Email or phone already exists.");
                return View("Create", member);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member= await _memberServices.GetMemberByIdAsync(id, ct);

            if(member is null)
            {

                TempData[key: "ErrorMassege"] = "member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        #endregion


        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {

            var result=await _memberServices.GetMemberHealthRecordAsync(id,ct);

            if(result is null)
            {
                TempData[key: "ErrorMessage"] = "  Health Record not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);

        }

       
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            ViewBag.Id = id;
            var member= await _memberServices.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData[key: "ErrorMessage"] = "  member not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);


        }

        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute]int id,MemberToUpdateViewModel model,CancellationToken ct)
        {
           
            if (!ModelState.IsValid)return View(model);

            var result=await _memberServices.UpdateMemberDetailsAsync(id,model,ct);
            if(result)
            

                TempData[key: "SuccessMessage"] = "Member Update Successfully   ";
            
            else
            
                TempData[key: "ErrorMessage"] = "  member not Found";
            return RedirectToAction(nameof(Index));

        }

        [HttpGet]

        public async Task<IActionResult>Delete( int id, CancellationToken ct)

        {
            ViewBag.Id=id;
            var member = await _memberServices.GetMemberByIdAsync(id, ct);
            if (member is null)
            {

                TempData[key: "ErrorMessage"] = "  member not Found";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        [HttpPost]

        public async Task<IActionResult> DeleteMember( int id, CancellationToken ct)

        {

            var result = await _memberServices.RemoveMemberAsync(id, ct);
            if (result)


                TempData[key: "SuccessMessage"] = "Member Update Successfully   ";

            else

                TempData[key: "ErrorMessage"] = "  member not Found";
            return RedirectToAction(nameof(Index));

        }
             
        







    }
}

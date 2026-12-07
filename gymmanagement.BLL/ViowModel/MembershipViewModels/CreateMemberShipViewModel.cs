using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.BLL.ViowModel.MembershipViewModels
{
    public class CreateMemberShipViewModel
    {
        [Required]
        public int PlanId { get; set; }
        [Required]
        public int MemberId { get; set; }
        public DateTime? StartDate { get; set; }

    }
}
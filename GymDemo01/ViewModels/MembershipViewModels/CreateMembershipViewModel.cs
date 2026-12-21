using System.ComponentModel.DataAnnotations;

namespace GymSystemDemo.ViewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage ="Please Choose Plan")]
        [Display(Name ="Plan")]
        public  int  PlanId { get; set; }
      
        [Required(ErrorMessage ="Please Choose Member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        
        [DataType(DataType.DateTime)]
        [Display(Name ="Start Date")]
        public DateTime? StartDate { get; set; }
    }
}

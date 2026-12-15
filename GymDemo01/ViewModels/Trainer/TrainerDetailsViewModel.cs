namespace GymSystemDemo.ViewModels.Trainer
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public DateTime HireDate { get; set; }

    }
}

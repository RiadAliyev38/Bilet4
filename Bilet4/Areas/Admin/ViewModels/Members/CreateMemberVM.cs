namespace Bilet4.Areas.Admin.ViewModels.Members
{
    public class CreateMemberVM
    {
        public string Fullname { get; set; }
        public int PositionId { get; set; }
        public List<Models.Position> Positions { get; set; }

        public IFormFile Photo { get; set; }

    }
}

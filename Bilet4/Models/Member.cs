using System.ComponentModel.DataAnnotations.Schema;
using Bilet4.Models.Base;

namespace Bilet4.Models
{
    public class Member: BaseEntity
    {
        public string Fullname { get; set; }
        public string Image { get; set; }


        public int PositionId { get; set; }

        public Position Position { get; set; }
    }
}

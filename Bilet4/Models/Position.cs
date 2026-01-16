using Bilet4.Models.Base;

namespace Bilet4.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; }
        public List<Member> Members { get; set; } = new List<Member>();
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Block
    {
        internal readonly object Residents;

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<HouseUnit>? HouseUnits { get; set; }

        //public static implicit operator Block(int? v)
        //{
        //    throw new NotImplementedException();
        }
    }


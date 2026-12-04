using ISA.Shared;

namespace ISA.Model
{ 
    public class Car: IDomainObject
    {
      
        public int Id { get; set; }
        public CarBrand Brand { get; set; }
        public decimal Price { get; set; }
    }
}
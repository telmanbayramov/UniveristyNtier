

using Core.Entities.Abstract;
using Entities.Comman;

namespace Entities.Concrete
{
    public class Product:BaseEntity,IEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        
    }
}

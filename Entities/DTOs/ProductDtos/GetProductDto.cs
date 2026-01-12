using System;
using System.Collections.Generic;
using System.Text;
using Core.Entities.Abstract;

namespace Entities.DTOs.ProductDtos
{
    public class GetProductDto:IDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }

    }
}

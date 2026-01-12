using AutoMapper;
using Business.Services.Abstract;
using DataAccess.Repositories.Abstract;
using Entities.DTOs.ProductDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrete
{
    public class ProductManager:IProductService
    {
        private readonly IProductRepository _repository;
        IMapper _mapper;


        public ProductManager(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetProductDto>> GetAllProductAsync()
        {
            var products = await _repository.GetAllAsync();
            return _mapper.Map<List<GetProductDto>>(products);
        }
    }
}

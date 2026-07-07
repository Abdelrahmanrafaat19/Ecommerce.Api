using AutoMapper;
using Ecommerce.Application.BaseSpecifications;
using Ecommerce.Application.common.Results;
using Ecommerce.Application.contracts;
using Ecommerce.Application.Dtos.ProductDtos;
using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities;


namespace Ecommerce.Application.Services
{
    public class ProductServices : IProductService
    {
        private readonly IUniteWork _unitwork;
        private readonly IMapper _mapper;


        public ProductServices(IUniteWork unitwork, IMapper mapper)
        {
            _unitwork = unitwork;
            _mapper = mapper;
        }
        public void AddProductAsync(ProductDtos product, CancellationToken cancelToken = default)
        {
            throw new NotImplementedException();
        }

        public void DeleteProductAsync(int id, CancellationToken cancelToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<IReadOnlyList<ProductDtos>>> GetAllProductAsync(int? typeId,int? brandId,string? nameOfProduct,CancellationToken cancelToken = default)
        {
            var spacificat = new ProductSpecification(typeId:typeId,brandId:brandId,nameOfProduct:nameOfProduct);

            var products = await _unitwork.GetRepositor<Product,int>().GetAllSpecificterAsync(spacificat, cancelToken);
            var mappedProducts= _mapper.Map< IReadOnlyList<ProductDtos>>(products);
            return Result<IReadOnlyList<ProductDtos>>.Success(mappedProducts);
        }


        public async Task<Result<IReadOnlyList<BrandDtos>>> GetAllProductBrandsAsync(CancellationToken cancelToken = default)
        {
            var brands = await _unitwork.GetRepositor<Brand, int>().GetAllAsync(cancelToken);
            var mappedBrands = _mapper.Map<IReadOnlyList<BrandDtos>>(brands);
            return Result<IReadOnlyList<BrandDtos>>.Success(mappedBrands);
        }

        public async Task<Result<IReadOnlyList<TypeDtos>>> GetAllProductTypesAsync(CancellationToken cancelToken = default)
        {
            var types = await _unitwork.GetRepositor<ProductType, int>().GetAllAsync(cancelToken);
            var mappedTypes= _mapper.Map<IReadOnlyList<TypeDtos>>(types);
            return Result<IReadOnlyList<TypeDtos>>.Success(mappedTypes);
        }

        public async Task<Result<ProductDtos>> GetProductByIdAsync(int id, CancellationToken cancelToken = default)
        {
            var spacificat = new ProductSpecification(id);

            var productById =await _unitwork.GetRepositor<Product,int>().GetByIdSpecification(spacificat, cancelToken);
            var mappedProduct=_mapper.Map<ProductDtos>(productById);
            return Result<ProductDtos>.Success(mappedProduct);
        }

        public void UpdateProductAsync(ProductDtos product, CancellationToken cancelToken = default)
        {
            throw new NotImplementedException();
        }
    }
}

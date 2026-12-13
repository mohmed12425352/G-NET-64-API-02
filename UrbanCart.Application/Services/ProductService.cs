using AutoMapper;
using UrbanCart.Application.Common;
using UrbanCart.Application.Contracts;
using UrbanCart.Application.DTOs.Product;
using UrbanCart.Application.Specifications;
using UrbanCart.Domain.Contracts;
using UrbanCart.Domain.Entities.Products;

namespace UrbanCart.Application.Services
{

    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken cancellationToken = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(cancellationToken);
            return Result<IReadOnlyList<BrandDto>>.Ok(_mapper.Map<IReadOnlyList<BrandDto>>(brands));
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken cancellationToken = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(cancellationToken);
            return Result<IReadOnlyList<TypeDto>>.Ok(_mapper.Map<IReadOnlyList<TypeDto>>(types));
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken cancellationToken = default)
        {

            var repo = _unitOfWork.GetRepository<Product, int>();

            var products = await repo.GetAllAsync(new ProductWithBrandAndTypeSpecifications(queryParams), cancellationToken);
            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpec = new ProductCountSpecifications(queryParams);
            var countOfAllProducts = await repo.CountAsync(countSpec);
            return Result<PaginatedResult<ProductDto>>.Ok(new PaginatedResult<ProductDto>(queryParams.pageIndex, queryParams.PageSize, countOfAllProducts, data));
        }


        public async Task<Result<ProductDto>> GetProductAsync(int id, CancellationToken cancellationToken = default)
        {
            var spec = new ProductWithBrandAndTypeSpecifications(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, cancellationToken);

            if (product is null)
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product with id {id} was not found."));

            return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
        }

    }
}

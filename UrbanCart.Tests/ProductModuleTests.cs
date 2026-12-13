using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UrbanCart.API.Controllers;
using UrbanCart.Application.Common;
using UrbanCart.Application.Contracts;
using UrbanCart.Application.DTOs.Product;
using UrbanCart.Application.Profiles;
using UrbanCart.Application.Services;
using UrbanCart.Domain.Common;
using UrbanCart.Domain.Contracts;
using UrbanCart.Domain.Entities.Products;
using UrbanCart.Infrastructure.Data;
using UrbanCart.Infrastructure.Repositories;
using Xunit;

namespace UrbanCart.Tests
{
    public class ProductModuleTests
    {
        [Fact]
        public void UnitOfWork_GetRepository_CachesByEntityType()
        {
            var options = new DbContextOptionsBuilder<StoreDbContext>().Options;
            using var context = new StoreDbContext(options);
            var uow = new UnitOfWork(context);

            var productRepo1 = uow.GetRepository<Product, int>();
            var productRepo2 = uow.GetRepository<Product, int>();
            var brandRepo = uow.GetRepository<ProductBrand, int>();

            Assert.Same(productRepo1, productRepo2);
            Assert.NotSame(productRepo1, brandRepo);
        }

        [Fact]
        public async Task ProductService_GetProductAsync_ReturnsNotFound_WhenMissing()
        {
            var uow = new FakeUnitOfWork();
            var mapper = CreateMapper();
            var service = new ProductService(uow, mapper);

            var result = await service.GetProductAsync(999);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.Errors[0].Type);
        }

        [Fact]
        public async Task ProductService_GetProductAsync_ReturnsOk_WhenExists()
        {
            var uow = new FakeUnitOfWork();
            uow.Products.Add(new Product
            {
                Id = 1,
                Name = "Classic White T-Shirt",
                Description = "Cotton tee",
                PictureUrl = "images/products/tee.jpg",
                Price = 120,
                ProductBrand = new ProductBrand { Id = 1, Name = "H&M" },
                ProductType = new ProductType { Id = 1, Name = "Tops" }
            });
            var mapper = CreateMapper();
            var service = new ProductService(uow, mapper);

            var result = await service.GetProductAsync(1);

            Assert.True(result.IsSuccess);
            Assert.Equal("Classic White T-Shirt", result.data.Name);
            Assert.Equal("https://localhost:7180/Files/images/products/tee.jpg", result.data.PictureUrl);
        }

        [Fact]
        public async Task ProductsController_GetProduct_Returns404_WhenNotFound()
        {
            var service = new FakeProductService();
            var controller = new ProductsController(service);

            var actionResult = await controller.GetProduct(404, CancellationToken.None);

            var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
            Assert.Equal(404, objectResult.StatusCode);
        }

        private static IMapper CreateMapper()
        {
            var urlOptions = Options.Create(new UrlSettings { BaseUrl = "https://localhost:7180/" });
            var expr = new MapperConfigurationExpression();
            expr.ConstructServicesUsing(type =>
                type == typeof(PictureUrlResolver) ? new PictureUrlResolver(urlOptions) : Activator.CreateInstance(type)!);
            expr.AddProfile<ProductProfile>();
            return new MapperConfiguration(expr).CreateMapper();
        }

        private sealed class FakeProductService : IProductService
        {
            public Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken cancellationToken = default)
                => Task.FromResult(Result<IReadOnlyList<BrandDto>>.Ok(Array.Empty<BrandDto>()));

            public Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken cancellationToken = default)
                => Task.FromResult(Result<PaginatedResult<ProductDto>>.Ok(new PaginatedResult<ProductDto>(1, 5, 0, Array.Empty<ProductDto>())));

            public Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken cancellationToken = default)
                => Task.FromResult(Result<IReadOnlyList<TypeDto>>.Ok(Array.Empty<TypeDto>()));

            public Task<Result<ProductDto>> GetProductAsync(int id, CancellationToken cancellationToken = default)
                => Task.FromResult(Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", "Not found")));
        }

        private sealed class FakeUnitOfWork : IUnitOfWork
        {
            public FakeGenericRepo<Product, int> Products { get; } = new();
            public FakeGenericRepo<ProductBrand, int> Brands { get; } = new();
            public FakeGenericRepo<ProductType, int> Types { get; } = new();

            public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
            {
                if (typeof(TEntity) == typeof(Product)) return (IGenericRepository<TEntity, TKey>)(object)Products;
                if (typeof(TEntity) == typeof(ProductBrand)) return (IGenericRepository<TEntity, TKey>)(object)Brands;
                return (IGenericRepository<TEntity, TKey>)(object)Types;
            }

            public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(1);
        }

        private sealed class FakeGenericRepo<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
        {
            private readonly List<TEntity> _items = [];
            public void Add(TEntity entity) => _items.Add(entity);
            public void Update(TEntity entity) { }
            public void Remove(TEntity entity) => _items.Remove(entity);
            public Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
                => Task.FromResult(_items.FirstOrDefault(x => EqualityComparer<TKey>.Default.Equals(x.Id, id)));
            public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
                => Task.FromResult<IReadOnlyList<TEntity>>(_items);
            public Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications, CancellationToken cancellationToken = default)
                => Task.FromResult<IReadOnlyList<TEntity>>(_items);
            public Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications, CancellationToken cancellationToken = default)
                => Task.FromResult(_items.FirstOrDefault());
            public Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications, CancellationToken cancellationToken = default)
                => Task.FromResult(_items.Count);
        }
    }
}

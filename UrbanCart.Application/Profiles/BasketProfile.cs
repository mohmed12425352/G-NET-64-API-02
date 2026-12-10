using AutoMapper;
using UrbanCart.Application.DTOs.Baskets;
using UrbanCart.Domain.Entities.Baskets;

namespace UrbanCart.Application.Profiles
{
    internal class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        }
    }
}

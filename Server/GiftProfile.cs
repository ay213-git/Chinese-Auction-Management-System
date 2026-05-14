using AutoMapper;
using EF_core.Models;
using EF_core.Models.DTO;
using projectApi.Models;




namespace EF_core
{
    public class GiftProfile : Profile
    {
        public GiftProfile()
        {
            CreateMap<Gift, GiftDTO>().ReverseMap();
            CreateMap<Purchase, PurchaseDTO>().ReverseMap(); // מאפשר גם מ-Purchase ל-PurchaseDTO
            CreateMap<Donor, DonorDTO>().ReverseMap();
            CreateMap<User, UserDTO>().ReverseMap();


        }
    }
    
}


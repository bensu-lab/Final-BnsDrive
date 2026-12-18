using AutoMapper;
using BnsDrive.Models;
using BnsDrive.ViewModels;

namespace BnsDrive.Mapping;

// AutoMapper profil sınıfı: Entity (Veritabanı) modelleri ile ViewModel'ler arasındaki
// veri dönüşümlerini tek satırda otomatik olarak gerçekleştirir.
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Araç <-> Araç Form ViewModel çift yönlü dönüşüm
        CreateMap<Vehicle, VehicleFormViewModel>().ReverseMap();

        // Kiralama -> Kiralama Oluşturma ViewModel dönüşümü
        CreateMap<RentalCreateViewModel, Rental>()
            .ForMember(dest => dest.Vehicle, opt => opt.Ignore());
    }
}

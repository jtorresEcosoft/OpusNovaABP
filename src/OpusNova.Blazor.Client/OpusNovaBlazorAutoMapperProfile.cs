using AutoMapper;
using OpusNova.Books;

namespace OpusNova.Blazor.Client;

public class OpusNovaBlazorAutoMapperProfile : Profile
{
    public OpusNovaBlazorAutoMapperProfile()
    {
        CreateMap<BookDto, CreateUpdateBookDto>();
        
        //Define your AutoMapper configuration here for the Blazor project.
    }
}
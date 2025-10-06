using AutoMapper;
using OpusNova.Books;

namespace OpusNova;

public class OpusNovaApplicationAutoMapperProfile : Profile
{
    public OpusNovaApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
    }
}

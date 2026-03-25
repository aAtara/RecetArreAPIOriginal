using AutoMapper;
using RecetArreAPI2.DTOs;
using RecetArreAPI2.DTOs.Categorias;
using RecetArreAPI2.DTOs.Comentarios;
using RecetArreAPI2.DTOs.Ingredientes;  
using RecetArreAPI2.Models;
using static RecetArreAPI2.DTOs.RecetaDTO;

namespace RecetArreAPI2.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ApplicationUser <-> ApplicationUserDto
            CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();

            // Categoria mappings
            CreateMap<Categoria, CategoriaDto>();
            CreateMap<CategoriaCreacionDto, Categoria>();
            CreateMap<CategoriaModificacionDto, Categoria>();

            // Ingrediente mappings
            CreateMap<Ingrediente, IngredienteDtos>();          // 👈 IngredienteDto -> IngredienteDtos
            CreateMap<DTOs.Categorias.IngredienteCreacionDto, Ingrediente>();
            CreateMap<DTOs.Categorias.IngredienteModificacionDto, Ingrediente>();

            // Receta mappings
            CreateMap<Receta, RecetaDTO>()
                .ForMember(dest => dest.CategoriaIds, opt => opt.MapFrom(src => src.Categorias.Select(c => c.Id)))
                .ForMember(dest => dest.IngredienteIds, opt => opt.MapFrom(src => src.Ingredientes.Select(i => i.Id)));
            CreateMap<RecetaCreacionDto, Receta>();
            CreateMap<RecetaModificacionDto, Receta>();

            // Comentario mappings
            CreateMap<Comentario, ComentarioDto>();
            CreateMap<ComentarioCreacionDto, Comentario>();
            CreateMap<ComentarioModificacionDto, Comentario>();
        }
    }
}
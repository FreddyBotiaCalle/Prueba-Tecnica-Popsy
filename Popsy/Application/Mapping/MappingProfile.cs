using AutoMapper;
using Popsy.Application.DTOs;
using Popsy.Domain.Entities;

namespace Popsy.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Usuario, UsuarioDto>();
        CreateMap<CreateUsuarioDto, Usuario>();
        CreateMap<UpdateUsuarioDto, Usuario>();

        CreateMap<Tarea, TareaDto>()
            .ForMember(dest => dest.UsuarioNombre,
                opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Nombre : string.Empty));

        CreateMap<CreateTareaDto, Tarea>();
        CreateMap<UpdateTareaDto, Tarea>();
    }
}
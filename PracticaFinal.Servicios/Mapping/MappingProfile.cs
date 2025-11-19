using AutoMapper;
using PracticaFinal.Entidades;
using PracticaFinal.Entidades.DTOs.Pais;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaFinal.Servicios.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            LoadPaisMapping();
        }

        private void LoadPaisMapping()
        {
            CreateMap<Pais, PaisListDto>();
            CreateMap<Pais,PaisEditDto>().ReverseMap();
            CreateMap<PaisEditDto, PaisListDto>();
        }
    }
}

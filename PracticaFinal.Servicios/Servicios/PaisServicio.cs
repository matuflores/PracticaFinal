using AutoMapper;
using PracticaFinal.DatosSql.Interfaces;
using PracticaFinal.Entidades;
using PracticaFinal.Entidades.DTOs.Pais;
using PracticaFinal.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaFinal.Servicios.Servicios
{
    public class PaisServicio : IPaisServicio
    {
        private readonly IPaisRepositorio _paisRepositorio;
        private readonly IMapper _mapper;

        public PaisServicio(IPaisRepositorio paisRepositorio, IMapper mapper)
        {
            _paisRepositorio = paisRepositorio;
            _mapper = mapper;
        }
        public bool Agregar(PaisEditDto paisDto, out List<string> errores)
        {
            errores = new List<string>();
            Pais pais = _mapper.Map<Pais>(paisDto);
            if (_paisRepositorio.Existe(pais))
            {
                errores.Add("Pais existente!");
                return false;
            }
            _paisRepositorio.Agregar(pais);
            return true;
        }

        public bool Borrar(int paisId, out List<string> errores)
        {
            errores = new List<string>();
            _paisRepositorio.Borrar(paisId);
            return true;
            //ACA NO ESTOY CHEQUEANDO SI ESTA RELACIONADO
        }

        public bool Editar(PaisEditDto paisDto, out List<string> errores)
        {
            errores = new List<string>();
            Pais pais = _mapper.Map<Pais>(paisDto);
            if (_paisRepositorio.Existe(pais))
            {
                errores.Add("Pais Existente!!" + Environment.NewLine + "Edicion denegada");
                return false;
            }
            _paisRepositorio.Editar(pais);
            return true;
        }

        public bool Existe(Pais pais)
        {
            return _paisRepositorio.Existe(pais);
        }

        public List<PaisListDto> GetPais(string? textoParaFiltrar = null)
        {
            var paises = _paisRepositorio.GetPais(textoParaFiltrar);
            return _mapper.Map<List<PaisListDto>>(paises);
        }

        public PaisEditDto? GetPorId(int paisId)
        {
            Pais? pais = _paisRepositorio.GetPorId(paisId);
            if (pais is null)
            {
                return null;
            }
            return _mapper.Map<PaisEditDto>(pais);
        }
    }
}

using PracticaFinal.Entidades;
using PracticaFinal.Entidades.DTOs.Pais;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaFinal.Servicios.Interfaces
{
    public interface IPaisServicio
    {
        bool Borrar(int paisId, out List<string> errores);
        bool Existe(Pais pais);
        List<PaisListDto> GetPais(string? textoParaFiltrar = null);
        bool Agregar(PaisEditDto paisDto, out List<string> errores);
        bool Editar(PaisEditDto paisDto, out List<string> errores);
        PaisEditDto? GetPorId(int paisId);
    }
}

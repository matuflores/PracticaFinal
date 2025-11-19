using Microsoft.EntityFrameworkCore;
using PracticaFinal.DatosSql.Interfaces;
using PracticaFinal.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaFinal.DatosSql.Repositorios
{
    public class PaisRepositorio : IPaisRepositorio
    {
        private readonly PracticaFinalDbContext? _dbContext;
        public PaisRepositorio(PracticaFinalDbContext? dbContext)
        {
            _dbContext = dbContext;
        }
        public void Agregar(Pais pais)
        {
            _dbContext.Paises.Add(pais);
            _dbContext.SaveChanges();
        }

        public void Borrar(int paisId)
        {
            var paisInDb=_dbContext.Paises.Find(paisId);
            if (paisInDb == null) return;
            _dbContext.Paises.Remove(paisInDb);
            _dbContext.ChangeTracker.Entries().ToList();
            _dbContext.SaveChanges();
        }

        public void Editar(Pais pais)
        {
            var paisInDb = _dbContext.Paises.Find(pais.PaisId);
            if (paisInDb == null) return;
            paisInDb.NombrePais = pais.NombrePais;
            _dbContext.ChangeTracker.Entries().ToList();
            _dbContext.SaveChanges();
        }


        public bool Existe(Pais pais)
        {
            return pais.PaisId == 0 ?
                _dbContext.Paises.Any(p => p.NombrePais == pais.NombrePais)
                : _dbContext.Paises.Any(p => p.NombrePais == pais.NombrePais
                && p.PaisId == pais.PaisId);
        }

        public List<Pais> GetPais(string? textoParaFiltrar = null)
        {
            return textoParaFiltrar is null ?
                _dbContext.Paises.AsNoTracking().ToList()
                : _dbContext.Paises.Where(p => p.NombrePais
                .StartsWith(textoParaFiltrar)).AsNoTracking().ToList();
        }

        public Pais? GetPorId(int paisId)
        {
            return _dbContext.Paises.AsNoTracking()
                .FirstOrDefault(p => p.PaisId == paisId);
        }
    }
}

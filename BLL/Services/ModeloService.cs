using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class ModeloService : IModeloService
    {
        private readonly HotelDbContext _context;

        public ModeloService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Modelo>> ObterTodosAsync()
        {
            return await _context.Modelos
                .Include(m => m.Marca)
                .OrderBy(m => m.Marca != null ? m.Marca.Nome : "")
                .ThenBy(m => m.Nome)
                .ToListAsync();
        }

        public async Task<IEnumerable<Modelo>> ObterPorMarcaAsync(int idMarca)
        {
            return await _context.Modelos
                .Include(m => m.Marca)
                .Where(m => m.IdMarca == idMarca)
                .OrderBy(m => m.Nome)
                .ToListAsync();
        }

        public async Task<Modelo?> ObterPorIdAsync(int id)
        {
            return await _context.Modelos
                .Include(m => m.Marca)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Modelo> AdicionarAsync(Modelo modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.Nome))
            {
                throw new Exception("O nome do modelo é obrigatório.");
            }

            if (modelo.IdMarca <= 0)
            {
                throw new Exception("Selecione uma marca válida.");
            }

            bool marcaExiste = await _context.Marcas.AnyAsync(m => m.Id == modelo.IdMarca);
            if (!marcaExiste)
            {
                throw new Exception("A marca selecionada não foi encontrada.");
            }

            bool existe = await _context.Modelos.AnyAsync(m => 
                m.IdMarca == modelo.IdMarca && 
                m.Nome.ToLower() == modelo.Nome.Trim().ToLower());

            if (existe)
            {
                throw new Exception("Já existe um modelo cadastrado com este nome para esta marca.");
            }

            modelo.Nome = modelo.Nome.Trim();
            _context.Modelos.Add(modelo);
            await _context.SaveChangesAsync();
            return modelo;
        }

        public async Task AtualizarAsync(Modelo modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.Nome))
            {
                throw new Exception("O nome do modelo é obrigatório.");
            }

            if (modelo.IdMarca <= 0)
            {
                throw new Exception("Selecione uma marca válida.");
            }

            bool existe = await _context.Modelos.AnyAsync(m => m.Id == modelo.Id);
            if (!existe)
            {
                throw new Exception("Modelo não encontrado para atualização.");
            }

            bool marcaExiste = await _context.Marcas.AnyAsync(m => m.Id == modelo.IdMarca);
            if (!marcaExiste)
            {
                throw new Exception("A marca selecionada não foi encontrada.");
            }

            bool nomeDuplicado = await _context.Modelos.AnyAsync(m => 
                m.Id != modelo.Id && 
                m.IdMarca == modelo.IdMarca && 
                m.Nome.ToLower() == modelo.Nome.Trim().ToLower());

            if (nomeDuplicado)
            {
                throw new Exception("Já existe outro modelo cadastrado com este nome para esta marca.");
            }

            modelo.Nome = modelo.Nome.Trim();
            _context.Modelos.Update(modelo);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var modelo = await _context.Modelos.FirstOrDefaultAsync(m => m.Id == id);
            if (modelo == null)
            {
                throw new Exception("Modelo não encontrado para exclusão.");
            }

            _context.Modelos.Remove(modelo);
            await _context.SaveChangesAsync();
        }
    }
}

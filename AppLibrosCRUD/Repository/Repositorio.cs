using AppLibrosCRUD.Data;
using AppLibrosCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace AppLibrosCRUD.Repository
{
    public class Repositorio : IRepository
    {
        private readonly ApplicationDbContext _contexto;

        public Repositorio(ApplicationDbContext context)
        {
            _contexto = context;
        }

        public async Task<Libro> ActualizarLibro(Libro model, int Id)
        {
            var libroDesdeBD = await _contexto.Libro.FindAsync(Id);
            libroDesdeBD.Titulo = model.Titulo;
            libroDesdeBD.Descripcion = model.Descripcion;
            libroDesdeBD.Autor = model.Autor;
            libroDesdeBD.Paginas = model.Paginas;
            libroDesdeBD.Precio = model.Precio;

            await _contexto.SaveChangesAsync();
            return libroDesdeBD;
        }

        public async Task<Libro> CrearLibro(Libro model)
        {
            if (model != null)
            {
                model.Fecha = DateTime.Now;
                await _contexto.AddAsync(model);
                await _contexto.SaveChangesAsync();
                return model;
            }
            else
                return new Libro();
        }

        public async Task EliminarLibro(int Id)
        {
            var libro = await _contexto.Libro.FindAsync(Id);
            _contexto.Remove(libro);
            await _contexto.SaveChangesAsync();
        }

        public async Task<Libro> GetLibroId(int Id)
        {
            var libro = await _contexto.Libro.FindAsync(Id);
            if (libro == null)
                return new Libro();

            return libro;
        }

        public Task<List<Libro>> GetLibros()
        {
            return _contexto.Libro.ToListAsync();
        }
    }
}

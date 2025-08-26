using AppLibrosCRUD.Models;

namespace AppLibrosCRUD.Repository
{
    public interface IRepository
    {
        public Task<List<Libro>> GetLibros();
        public Task<Libro> GetLibroId(int Id);
        public Task<Libro> CrearLibro(Libro model);
        public Task<Libro> ActualizarLibro(Libro model, int Id);
        public Task EliminarLibro(int Id);
    }
}

using DataAccess.Contexto;
using Dominio;
using IDataAccess;

namespace DataAccess;

public class UsuarioRepositorio(AppDbContext context) : Repositorio<Usuario>(context), IUsuarioRepositorio
{
    public Usuario? ObtenerPorEmail(string email)
    {
        Usuario? usuario = Contexto.Usuarios.FirstOrDefault(u => u.Email == email);
        return usuario;
    }

    public IEnumerable<Usuario> Buscar(string? nombre, string? apellido)
    {
        return Contexto.Usuarios
            .Where(u =>
                (string.IsNullOrEmpty(nombre) || (u.Nombre != null && u.Nombre.Contains(nombre))) &&
                (string.IsNullOrEmpty(apellido) || (u.Apellido != null && u.Apellido.Contains(apellido))))
            .ToList();
    }

    public override void Modificar(Usuario usuarioActualizado)
    {
        var usuarioExistente = Contexto.Usuarios.Find(usuarioActualizado.Id);
        if(usuarioExistente == null)
        {
            return;
        }

        usuarioExistente.Nombre = usuarioActualizado.Nombre;
        usuarioExistente.Apellido = usuarioActualizado.Apellido;
        usuarioExistente.Email = usuarioActualizado.Email;
        usuarioExistente.Telefono = usuarioActualizado.Telefono;
        Contexto.SaveChanges();
    }
}

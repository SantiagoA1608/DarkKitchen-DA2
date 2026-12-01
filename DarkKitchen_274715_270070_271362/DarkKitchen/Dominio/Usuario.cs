using Dominio.Enums;
using Dominio.Excepciones;

namespace Dominio;
public class Usuario
{
    public Guid Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Email { get; set; }
    public string? Contrasena { get; set; }
    public string? Telefono { get; set; }
    public RolUsuario Rol { get; set; }

    public void ValidarNombre()
    {
        if(Nombre == null || Nombre.Trim().Length == 0)
        {
            throw new ExcepcionUsuarioInvalido("El nombre no puede ser nulo ni vacío");
        }
    }

    public void ValidarEmail()
    {
        if(Email == null || !Email.Contains('@'))
        {
            throw new ExcepcionUsuarioInvalido("El email debe tener un formato válido");
        }
    }

    public void ValidarApellido()
    {
        if(Apellido == null)
        {
            throw new ExcepcionUsuarioInvalido("El apellido no puede ser nulo");
        }
        else if(Apellido.Length < 3)
        {
            throw new ExcepcionUsuarioInvalido("El apellido debe tener al menos 3 caracteres");
        }
        else if(Apellido.Length > 25)
        {
            throw new ExcepcionUsuarioInvalido("El apellido debe tener como máximo 25 caracteres");
        }
    }

    public void ValidarTelefono()
    {
        if(Telefono == null || !System.Text.RegularExpressions.Regex.IsMatch(Telefono, @"^09\d{7}$"))
        {
            throw new ExcepcionUsuarioInvalido("El teléfono debe ser un celular uruguayo válido (09XXXXXXX)");
        }
    }

    public void ValidarContrasena()
    {
        if(Contrasena == null)
        {
            throw new ExcepcionUsuarioInvalido("La contraseña no puede ser nula");
        }
        else if(Contrasena.Length < 15)
        {
            throw new ExcepcionUsuarioInvalido("La contraseña debe tener al menos 15 caracteres");
        }
        else if(Contrasena.Length > 25)
        {
            throw new ExcepcionUsuarioInvalido("La contraseña debe tener como máximo 25 caracteres");
        }
        else if(!Contrasena.Any(char.IsUpper))
        {
            throw new ExcepcionUsuarioInvalido("La contraseña debe tener al menos una mayúscula");
        }
        else if(!Contrasena.Any(char.IsLower))
        {
            throw new ExcepcionUsuarioInvalido("La contraseña debe tener al menos una minúscula");
        }
        else if(!Contrasena.Any(char.IsDigit))
        {
            throw new ExcepcionUsuarioInvalido("La contraseña debe tener al menos un dígito");
        }
        else if(!Contrasena.Any(c => !char.IsLetterOrDigit(c)))
        {
            throw new ExcepcionUsuarioInvalido("La contraseña debe tener al menos un símbolo");
        }

        for(var i = 0; i < Contrasena.Length - 2; i++)
        {
            if(char.IsDigit(Contrasena[i]) &&
                Contrasena[i + 1] == Contrasena[i] + 1 &&
                Contrasena[i + 2] == Contrasena[i] + 2)
            {
                throw new ExcepcionUsuarioInvalido("La contraseña no puede contener secuencias numéricas consecutivas");
            }
        }
    }
}

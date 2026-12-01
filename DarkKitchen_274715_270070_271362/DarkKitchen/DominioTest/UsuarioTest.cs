using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;

namespace DominioTest;

[TestClass]
public class UsuarioTest
{
    [TestInitialize]
    public void SetUp()
    {
    }

    [TestMethod]
    public void ValidarNombre_NombreValido_NoLanzaExcepcion()
    {
        var usuario = new Usuario { Nombre = "Juan Perez" };

        usuario.ValidarNombre();
    }

    [TestMethod]
    public void ValidarNombre_NombreNulo_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Nombre = null };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarNombre);
    }

    [TestMethod]
    public void ValidarNombre_NombreVacio_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Nombre = "   " };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarNombre);
    }

    [TestMethod]
    public void ValidarEmail_EmailValido_NoLanzaExcepcion()
    {
        var usuario = new Usuario { Email = "juan@example.com" };

        usuario.ValidarEmail();
    }

    [TestMethod]
    public void ValidarEmail_EmailNulo_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Email = null };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarEmail);
    }

    [TestMethod]
    public void ValidarEmail_EmailSinArroba_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Email = "juanexample.com" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarEmail);
    }

    [TestMethod]
    public void ValidarApellido_ApellidoValido_NoLanzaExcepcion()
    {
        var usuario = new Usuario { Apellido = "Perez" };

        usuario.ValidarApellido();
    }

    [TestMethod]
    public void ValidarApellido_ApellidoNulo_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Apellido = null };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarApellido);
    }

    [TestMethod]
    public void ValidarApellido_ApellidoMenorTresCaracteres_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Apellido = "Pe" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarApellido);
    }

    [TestMethod]
    public void ValidarApellido_ApellidoMayorVeinticincoCaracteres_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Apellido = "ApellidoDemasiadoLargoParaUsuario" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarApellido);
    }

    [TestMethod]
    public void ValidarTelefono_TelefonoValido_NoLanzaExcepcion()
    {
        var usuario = new Usuario { Telefono = "099123456" };

        usuario.ValidarTelefono();
    }

    [TestMethod]
    public void ValidarTelefono_TelefonoNulo_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Telefono = null };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarTelefono);
    }

    [TestMethod]
    public void ValidarTelefono_TelefonoFormatoInvalido_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Telefono = "21234567" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarTelefono);
    }

    [TestMethod]
    public void ValidarContrasena_ContrasenaValida_NoLanzaExcepcion()
    {
        var usuario = new Usuario { Contrasena = "Contrasena@Valida1" };

        usuario.ValidarContrasena();
    }

    [TestMethod]
    public void ValidarContrasena_ContrasenaNula_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = null };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_ContrasenaCorta_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "Abc1!" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_ContrasenaMuyLarga_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "Contrasena@Valida1Larga999" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_SinMayuscula_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "contrasena@valida1" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_SinMinuscula_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "CONTRASENA@VALID1" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_SinSimbolo_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "ContrasenaValida1" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_SinDigito_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "Contrasena@Valida" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void ValidarContrasena_ConSecuenciaNumerica_DebeLanzarExcepcion()
    {
        var usuario = new Usuario { Contrasena = "Contrasena@123Def" };

        Assert.ThrowsException<ExcepcionUsuarioInvalido>(usuario.ValidarContrasena);
    }

    [TestMethod]
    public void CrearUsuario_UsuarioValido_SeCreaCorrectamente()
    {
        var id = Guid.NewGuid();
        var usuario = new Usuario
        {
            Id = id,
            Nombre = "Juan Perez Lopez",
            Apellido = "Perez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        Assert.AreEqual(id, usuario.Id);
        Assert.AreEqual("Juan Perez Lopez", usuario.Nombre);
        Assert.AreEqual("Perez", usuario.Apellido);
        Assert.AreEqual("juan.perez@example.com", usuario.Email);
        Assert.AreEqual("099123456", usuario.Telefono);
        Assert.AreEqual("Contrasena@Valida1", usuario.Contrasena);
        Assert.AreEqual(RolUsuario.Cliente, usuario.Rol);
    }
}

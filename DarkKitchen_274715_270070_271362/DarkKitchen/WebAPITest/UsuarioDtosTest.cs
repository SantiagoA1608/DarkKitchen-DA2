using Dominio;
using Dominio.Enums;
using WebAPI.Controllers.Usuarios.Modelos.Entrada;
using WebAPI.Controllers.Usuarios.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class UsuarioDtosTest
{
    [TestMethod]
    public void AltaUsuarioRequest_GetSet_FuncionaCorrectamente()
    {
        var request = new AltaUsuarioRequest
        {
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "j@e.com",
            Telefono = "099111222",
            Contrasena = "Pass123!Pass45",
            Rol = RolUsuario.Cliente
        };

        Assert.AreEqual("Juan", request.Nombre);
        Assert.AreEqual("Perez", request.Apellido);
        Assert.AreEqual("j@e.com", request.Email);
        Assert.AreEqual("099111222", request.Telefono);
        Assert.AreEqual("Pass123!Pass45", request.Contrasena);
        Assert.AreEqual(RolUsuario.Cliente, request.Rol);
    }

    [TestMethod]
    public void AltaUsuarioRequest_ToEntity_MapeaTodosLosCampos()
    {
        var request = new AltaUsuarioRequest
        {
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "j@e.com",
            Telefono = "099111222",
            Contrasena = "Pass123!Pass45",
            Rol = RolUsuario.Administrativo
        };

        var entidad = request.ToEntity();

        Assert.AreEqual("Juan", entidad.Nombre);
        Assert.AreEqual("Perez", entidad.Apellido);
        Assert.AreEqual("j@e.com", entidad.Email);
        Assert.AreEqual("099111222", entidad.Telefono);
        Assert.AreEqual("Pass123!Pass45", entidad.Contrasena);
        Assert.AreEqual(RolUsuario.Administrativo, entidad.Rol);
    }

    [TestMethod]
    public void RegistroRequest_GetSet_FuncionaCorrectamente()
    {
        var request = new RegistroRequest
        {
            Nombre = "Ana",
            Apellido = "Martinez",
            Email = "a@m.com",
            Contrasena = "Pass123!Pass45",
            Telefono = "098112233"
        };

        Assert.AreEqual("Ana", request.Nombre);
        Assert.AreEqual("Martinez", request.Apellido);
        Assert.AreEqual("a@m.com", request.Email);
        Assert.AreEqual("Pass123!Pass45", request.Contrasena);
        Assert.AreEqual("098112233", request.Telefono);
    }

    [TestMethod]
    public void RegistroRequest_ToEntity_MapeaTodosLosCampos()
    {
        var request = new RegistroRequest
        {
            Nombre = "Ana",
            Apellido = "Martinez",
            Email = "a@m.com",
            Contrasena = "Pass123!Pass45",
            Telefono = "098112233"
        };

        var entidad = request.ToEntity();

        Assert.AreEqual("Ana", entidad.Nombre);
        Assert.AreEqual("Martinez", entidad.Apellido);
        Assert.AreEqual("a@m.com", entidad.Email);
        Assert.AreEqual("Pass123!Pass45", entidad.Contrasena);
        Assert.AreEqual("098112233", entidad.Telefono);
    }

    [TestMethod]
    public void ModificarUsuarioRequest_GetSet_FuncionaCorrectamente()
    {
        var request = new ModificarUsuarioRequest
        {
            Nombre = "Carlos",
            Apellido = "Lopez",
            Email = "c@l.com",
            Telefono = "097556677"
        };

        Assert.AreEqual("Carlos", request.Nombre);
        Assert.AreEqual("Lopez", request.Apellido);
        Assert.AreEqual("c@l.com", request.Email);
        Assert.AreEqual("097556677", request.Telefono);
    }

    [TestMethod]
    public void ModificarUsuarioRequest_ToEntity_AsignaIdYMapeaCampos()
    {
        var id = Guid.NewGuid();
        var request = new ModificarUsuarioRequest
        {
            Nombre = "Carlos",
            Apellido = "Lopez",
            Email = "c@l.com",
            Telefono = "097556677"
        };

        var entidad = request.ToEntity(id);

        Assert.AreEqual(id, entidad.Id);
        Assert.AreEqual("Carlos", entidad.Nombre);
        Assert.AreEqual("Lopez", entidad.Apellido);
        Assert.AreEqual("c@l.com", entidad.Email);
        Assert.AreEqual("097556677", entidad.Telefono);
    }

    [TestMethod]
    public void AltaUsuarioResponse_Constructor_CopiaCamposDelUsuario()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Pedro",
            Apellido = "Gomez",
            Email = "p@g.com",
            Telefono = "099887766",
            Rol = RolUsuario.Preparador
        };

        var response = new AltaUsuarioResponse(usuario);

        Assert.AreEqual(usuario.Id.ToString(), response.Id);
        Assert.AreEqual("Pedro", response.Nombre);
        Assert.AreEqual("Gomez", response.Apellido);
        Assert.AreEqual("p@g.com", response.Email);
        Assert.AreEqual("099887766", response.Telefono);
    }

    [TestMethod]
    public void AltaUsuarioResponse_RolGetSet_FuncionaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "X",
            Apellido = "Y",
            Email = "x@y.com",
            Telefono = "099000000",
            Rol = RolUsuario.Cliente
        };
        var response = new AltaUsuarioResponse(usuario);

        response.Rol = RolUsuario.Administrativo;

        Assert.AreEqual(RolUsuario.Administrativo, response.Rol);
    }

    [TestMethod]
    public void RegistroResponse_Constructor_CopiaCamposDelUsuario()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Lucia",
            Apellido = "Diaz",
            Email = "l@d.com",
            Telefono = "099334455"
        };

        var response = new RegistroResponse(usuario);

        Assert.AreEqual(usuario.Id.ToString(), response.Id);
        Assert.AreEqual("Lucia", response.Nombre);
        Assert.AreEqual("Diaz", response.Apellido);
        Assert.AreEqual("l@d.com", response.Email);
        Assert.AreEqual("099334455", response.Telefono);
    }

    [TestMethod]
    public void RegistroResponse_Setters_FuncionanCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "n",
            Apellido = "a",
            Email = "e",
            Telefono = "t"
        };
        var response = new RegistroResponse(usuario)
        {
            Id = "id-modificado",
            Nombre = "n-modificado",
            Apellido = "a-modificado",
            Email = "e-modificado",
            Telefono = "t-modificado"
        };

        Assert.AreEqual("id-modificado", response.Id);
        Assert.AreEqual("n-modificado", response.Nombre);
        Assert.AreEqual("a-modificado", response.Apellido);
        Assert.AreEqual("e-modificado", response.Email);
        Assert.AreEqual("t-modificado", response.Telefono);
    }

    [TestMethod]
    public void UsuarioDto_Constructor_CopiaCamposDelUsuario()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Sofia",
            Apellido = "Vera",
            Email = "s@v.com",
            Telefono = "099001122",
            Rol = RolUsuario.Administrativo
        };

        var dto = new UsuarioDto(usuario);

        Assert.AreEqual(usuario.Id.ToString(), dto.Id);
        Assert.AreEqual("Sofia", dto.Nombre);
        Assert.AreEqual("Vera", dto.Apellido);
        Assert.AreEqual("s@v.com", dto.Email);
        Assert.AreEqual("099001122", dto.Telefono);
        Assert.AreEqual("Administrativo", dto.Rol);
    }

    [TestMethod]
    public void UsuarioDto_Setters_FuncionanCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "n",
            Apellido = "a",
            Email = "e",
            Telefono = "t",
            Rol = RolUsuario.Cliente
        };
        var dto = new UsuarioDto(usuario)
        {
            Id = "x",
            Nombre = "y",
            Apellido = "z",
            Email = "w",
            Telefono = "p",
            Rol = "Preparador"
        };

        Assert.AreEqual("x", dto.Id);
        Assert.AreEqual("y", dto.Nombre);
        Assert.AreEqual("z", dto.Apellido);
        Assert.AreEqual("w", dto.Email);
        Assert.AreEqual("p", dto.Telefono);
        Assert.AreEqual("Preparador", dto.Rol);
    }

    [TestMethod]
    public void ObtenerUsuariosResponse_Constructor_MapeaListaCompleta()
    {
        var usuarios = new List<Usuario>
        {
            new Usuario { Id = Guid.NewGuid(), Nombre = "A", Apellido = "B", Email = "a@b.com", Telefono = "1", Rol = RolUsuario.Cliente },
            new Usuario { Id = Guid.NewGuid(), Nombre = "C", Apellido = "D", Email = "c@d.com", Telefono = "2", Rol = RolUsuario.Preparador }
        };

        var response = new ObtenerUsuariosResponse(usuarios);

        Assert.AreEqual(2, response.Usuarios.Count());
        Assert.AreEqual("A", response.Usuarios.First().Nombre);
        Assert.AreEqual("Preparador", response.Usuarios.Last().Rol);
    }

    [TestMethod]
    public void ObtenerUsuariosResponse_Constructor_ListaVacia_DevuelveColeccionVacia()
    {
        var response = new ObtenerUsuariosResponse([]);

        Assert.AreEqual(0, response.Usuarios.Count());
    }

    [TestMethod]
    public void ObtenerUsuariosResponse_Setter_PermiteAsignarOtraColeccion()
    {
        var response = new ObtenerUsuariosResponse([]);
        var nueva = new List<UsuarioDto>
        {
            new UsuarioDto(new Usuario { Id = Guid.NewGuid(), Nombre = "Z", Apellido = "Z", Email = "z@z.com", Telefono = "1", Rol = RolUsuario.Cliente })
        };

        response.Usuarios = nueva;

        Assert.AreEqual(1, response.Usuarios.Count());
    }
}

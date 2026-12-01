using System.Reflection;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;
using ILogicaNegocio.Modelos;

namespace LogicaNegocio;

public class ImportadorManager(string? pluginsPath = null) : IImportadorManager
{
    private readonly string _pluginsPath = pluginsPath ?? Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Plugins");

    public IEnumerable<ImportadorDisponibleDto> ObtenerImportadoresDisponibles()
    {
        var tipos = ObtenerTiposDePlugins();
        var disponibles = new List<ImportadorDisponibleDto>();

        foreach(var tipo in tipos)
        {
            var instancia = (IImportador)Activator.CreateInstance(tipo)!;
            disponibles.Add(new ImportadorDisponibleDto
            {
                Nombre = instancia.Nombre,
                Descripcion = instancia.Descripcion
            });
        }

        return disponibles;
    }

    public IImportador ObtenerImportador(string nombre)
    {
        if(string.IsNullOrWhiteSpace(nombre))
        {
            throw new ExcepcionObjetoNoEncontrado("El nombre del importador no puede estar vacío");
        }

        var tipos = ObtenerTiposDePlugins();

        foreach(var tipo in tipos)
        {
            var instancia = (IImportador)Activator.CreateInstance(tipo)!;
            if(instancia.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                return instancia;
            }
        }

        throw new ExcepcionObjetoNoEncontrado($"El importador '{nombre}' no fue encontrado.");
    }

    private IEnumerable<Type> ObtenerTiposDePlugins()
    {
        if(!Directory.Exists(_pluginsPath))
        {
            return Enumerable.Empty<Type>();
        }

        var todosLosTipos = new List<Type>();
        var dllFiles = Directory.GetFiles(_pluginsPath, "*.dll");

        foreach(var dllPath in dllFiles)
        {
            try
            {
                var assembly = Assembly.LoadFrom(dllPath);
                var pluginTypes = assembly.GetTypes()
                    .Where(t => typeof(IImportador).IsAssignableFrom(t)
                             && !t.IsAbstract
                             && !t.IsInterface
                             && t.GetConstructor(Type.EmptyTypes) != null);

                todosLosTipos.AddRange(pluginTypes);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error al cargar plugin desde {dllPath}: {ex.Message}");
            }
        }

        return todosLosTipos;
    }
}

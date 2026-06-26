using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MixologyHub.Data;
using MixologyHub.Models;

namespace MixologyHub.Controllers;

public class HomeController : Controller
{
    // 🔌 Creamos la variable que guardará nuestra conexión a la BD
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HomeController> _logger;

    // 📥 Le pedimos a .NET que nos "inyecte" la base de datos aquí y fucionamos
    public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // 💡 SOLUCIÓN TEMPORAL: Sacamos la lista a nivel de clase y la hacemos 'static' 
    // para que mantenga los datos en memoria mientras la app corra.
    // private static List<Coctel> _listaCocteles = new List<Coctel>
    
    //AHORA PARA USARLA EN DB:
    // 🍸 1. MOSTRAR TODOS LOS COCTELES DESDE MYSQL
    public IActionResult Index()
    {
        // Vamos a la tabla física de XAMPP y traemos la lista real
        var listaDb = _context.Cocteles.ToList();
        return View(listaDb);
    }

    // 📄 2. MOSTRAR FORMULARIO DE REGISTRO
    public IActionResult Crear()
    {
        return View();
    }

    // 💾 3. RECIBIR EL NUEVO COCTEL Y GUARDARLO EN MYSQL
    [HttpPost]
    public IActionResult Crear(Coctel nuevoCoctel)
    {
        if (ModelState.IsValid)
        {
            // ➕ Agregamos el objeto directo al molde de la tabla
            _context.Cocteles.Add(nuevoCoctel);

            // 💾 Guardamos los cambios físicamente en tu base de datos
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        
        return View(nuevoCoctel);
    }

    // 🔍 4. MODO DETALLE: Busca un coctel por su ID en MySQL
    public IActionResult Detalle(int id)
    {
        var coctel = _context.Cocteles.FirstOrDefault(c => c.Id == id);
        
        if (coctel == null)
        {
            return RedirectToAction("Error");
        }

        return View(coctel);
    }

    // 🗑️ 5. MODO BORRAR: Elimina el registro de la base de datos
    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        var coctelABorrar = _context.Cocteles.FirstOrDefault(c => c.Id == id);
        
        if (coctelABorrar != null)
        {
            _context.Cocteles.Remove(coctelABorrar);
            _context.SaveChanges(); // Guardamos el borrado en XAMPP
        }

        return RedirectToAction("Index");
    }

    // 📄 6. MOSTRAR FORMULARIO DE EDICIÓN CON DATOS DE LA DB
    [HttpGet]
    public IActionResult Editar(int id)
    {
        var coctel = _context.Cocteles.FirstOrDefault(c => c.Id == id);
        
        if (coctel == null)
        {
            return RedirectToAction("Error");
        }

        return View(coctel);
    }

    // 💾 7. GUARDAR CAMBIOS DE EDICIÓN EN MYSQL
    [HttpPost]
    public IActionResult Editar(Coctel coctelModificado)
    {
        if (coctelModificado == null)
        {
            return RedirectToAction("Index");
        }

        var coctelExistente = _context.Cocteles.FirstOrDefault(c => c.Id == coctelModificado.Id);

        if (coctelExistente != null)
        {
            // Actualizamos los campos
            coctelExistente.Nombre = coctelModificado.Nombre;
            coctelExistente.Description = coctelModificado.Description;
            coctelExistente.ImagenURL = coctelModificado.ImagenURL;
            coctelExistente.LlevaAlcohol = coctelModificado.LlevaAlcohol;

            _context.SaveChanges(); // Sincronizamos los cambios con MySQL
        }

        return RedirectToAction("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
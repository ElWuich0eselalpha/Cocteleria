using System.ComponentModel.DataAnnotations;//Validación antes de que rompa la DB con datos nulos

namespace MixologyHub.Models;

public class Coctel
{
    public int Id{get; set;}

    [Required(ErrorMessage ="¡El Nombre del coctel es obligatorio!")]
    [StringLength(50,ErrorMessage ="El nombre debe de contener mas de 50 caracteres.")]
    public string Nombre {get; set;} = string.Empty;
    [Required(ErrorMessage ="Debes de agreafar una descripcción para saber que lleva")]
    [StringLength(500,ErrorMessage ="Descripcción muy larga, reduce tus caractares.")]
    public string Description {get; set;} = string.Empty;
    [Required(ErrorMessage ="Por favor, dinos si lleva alchol o no.")]
    public bool LlevaAlcohol {get; set;}
    [Required(ErrorMessage ="La URL de la imagen es nesesaria para el coctel")]
    [Url(ErrorMessage ="Por favor, introduce una dirección URL valida(SUGERENCIA: COPIA LA URL DE LA IMAGEN QUE DESEAS PONER)")]
    public string ImagenURL {get; set;} = string.Empty;
}
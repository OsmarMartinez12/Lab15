namespace Zoologico.Models
{
    public record Animal
    (
        string NombrePropio,
        string Especie,
        string TipoAlimentacion,
        int TiempoMaximoVida
    );
}
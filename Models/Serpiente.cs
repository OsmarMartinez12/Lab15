namespace Zoologico.Models
{
    public record Serpiente
    (
        string NombrePropio,
        string Especie,
        string TipoAlimentacion,
        int TiempoMaximoVida,
        bool EsVenenosa,
        double LongitudMaxima
    ) : Animal(
        NombrePropio,
        Especie,
        TipoAlimentacion,
        TiempoMaximoVida
    );
}
namespace Zoologico.Models
{
    public record Ave
    (
        string NombrePropio,
        string Especie,
        string TipoAlimentacion,
        int TiempoMaximoVida,
        bool Vuela,
        int PeriodoIncubacion
    ) : Animal(
        NombrePropio,
        Especie,
        TipoAlimentacion,
        TiempoMaximoVida
    );
}
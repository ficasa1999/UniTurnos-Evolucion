using System.Collections.Generic;

namespace UniTurnos_II.FactoryCitas
{
    public interface ICitaRepository
    {
        void Guardar(ICita cita);
        IReadOnlyList<ICita> ObtenerTodas();
    }
}

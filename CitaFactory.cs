using System;
using UniTurnos_II.FactoryCitas;

namespace UniTurnos
{
    public class CitaFactory
    {
        public static ICita CrearCita(string tipoServicio)
        {
            if (string.IsNullOrWhiteSpace(tipoServicio))
            {
                throw new ArgumentException("El tipo de servicio no puede ser nulo ni estar vacío.", nameof(tipoServicio));
            }

            string tipoNormalizado = tipoServicio.Trim().ToLowerInvariant();

            return tipoNormalizado switch
            {
                "academica" => new CitaAcademica(),
                "asesoria" => new CitaAsesoria(),
                _ => throw new ArgumentException($"El tipo de servicio '{tipoServicio}' no está registrado.", nameof(tipoServicio))
            };
        }
    }
}
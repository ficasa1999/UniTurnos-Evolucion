namespace UniTurnos_II.FactoryCitas
{
    public class CitaRepositoryMemoria : ICitaRepository
    {
        private readonly List<ICita> _citas = new List<ICita>();

        public void Guardar(ICita cita)
        {
            if (cita == null)
                throw new ArgumentNullException(nameof(cita), "No se puede guardar una cita nula.");

            _citas.Add(cita);
        }

        public IReadOnlyList<ICita> ObtenerTodas()
        {
            return _citas.AsReadOnly();
        }
    }
}
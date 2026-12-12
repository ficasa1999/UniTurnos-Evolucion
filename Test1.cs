using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using UniTurnos;
using UniTurnos_II.FactoryCitas;

namespace UniTurnos.Tests
{
    [TestClass]
    public class CitaFactoryTests
    {
        [TestMethod]
        public void CP01_CrearCita_TipoAcademica_RetornaCitaAcademica()
        {
            // Arrange & Act
            ICita cita = CitaFactory.CrearCita("academica");

            // Assert
            Assert.IsNotNull(cita);
            Assert.IsInstanceOfType(cita, typeof(CitaAcademica));
            cita.ProcesarSolicitud();
        }

        [TestMethod]
        public void CP02_CrearCita_TipoAsesoria_RetornaCitaAsesoria()
        {
            // Arrange & Act
            ICita cita = CitaFactory.CrearCita("asesoria");

            // Assert
            Assert.IsNotNull(cita);
            Assert.IsInstanceOfType(cita, typeof(CitaAsesoria));
            cita.ProcesarSolicitud();
        }

        [TestMethod]
        public void CP03_CrearCita_TipoInvalido_LanzaArgumentException()
        {
            // Arrange
            string tipoInvalido = "reincorporacion";
            ArgumentException? excepcionCapturada = null;

            // Act
            try
            {
                CitaFactory.CrearCita(tipoInvalido);
            }
            catch (ArgumentException ex)
            {
                excepcionCapturada = ex;
            }

            // Assert
            Assert.IsNotNull(excepcionCapturada);
            Assert.IsTrue(excepcionCapturada.Message.Contains("no está registrado"));
        }

        [TestMethod]
        public void CP04_CrearCita_Mayusculas_RetornaTipoValido()
        {
            // Arrange & Act
            ICita cita = CitaFactory.CrearCita("ACADEMICA");

            // Assert
            Assert.IsNotNull(cita);
            Assert.IsInstanceOfType(cita, typeof(CitaAcademica));
        }

        [TestMethod]
        public void CP05_Integracion_MultiplesCitasYProcesamiento()
        {
            // Arrange & Act
            ICita citaAcademica = CitaFactory.CrearCita("academica");
            ICita citaAsesoria = CitaFactory.CrearCita("asesoria");

            // Assert
            Assert.IsNotNull(citaAcademica);
            Assert.IsNotNull(citaAsesoria);
            citaAcademica.ProcesarSolicitud();
            citaAsesoria.ProcesarSolicitud();
        }

        [TestMethod]
        public void CP06_CrearCita_NuloOVacio_LanzaArgumentExceptionControlada()
        {
            string?[] entradasInvalidas = { null, "", "   " };

            foreach (var entrada in entradasInvalidas)
            {
                bool lanzoArgumentException = false;
                try
                {
                    CitaFactory.CrearCita(entrada!);
                }
                catch (ArgumentException)
                {
                    lanzoArgumentException = true;
                }

                Assert.IsTrue(lanzoArgumentException);
            }
        }

        [TestMethod]
        public void CP07_CrearCita_ConEspaciosYMayusculas_NormalizaYCreaCorrectamente()
        {
            ICita cita = CitaFactory.CrearCita("  AsEsOrIa  ");
            Assert.IsNotNull(cita);
            Assert.IsInstanceOfType(cita, typeof(CitaAsesoria));
        }

        [TestMethod]
        public void CP08_RepositorioMemoria_GuardaYConsultaCitasCorrectamente()
        {
            ICitaRepository repo = new CitaRepositoryMemoria();
            ICita cita1 = CitaFactory.CrearCita("academica");
            ICita cita2 = CitaFactory.CrearCita("asesoria");

            repo.Guardar(cita1);
            repo.Guardar(cita2);

            Assert.AreEqual(2, repo.ObtenerTodas().Count);
        }

        [TestMethod]
        public void CP09_CrearCita_TipoNoRegistrado_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() => CitaFactory.CrearCita("odontologia"));
        }
    }
}
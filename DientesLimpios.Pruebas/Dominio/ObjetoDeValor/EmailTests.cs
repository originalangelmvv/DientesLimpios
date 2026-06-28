using DientesLimpios.Dominio.Excepciones;
using DientesLimpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.ObjetoDeValor
{
    [TestClass]
    public class EmailTests
    {

        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_EmailNulo_LanzaExcepcion()
        {
            new Email(null!);
        }

        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Contructor_EmailSinArroba_LanzarExepcion()
        {
            new Email("felipe.com");
        }

        [TestMethod]
        public void Contructor_EmailValido_NoLanzaExcepcion()
        {
            new Email("felipe@ejemplo.com");
        }
    }
}

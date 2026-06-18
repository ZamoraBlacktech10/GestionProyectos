using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProyectos.Business
{
    // Esta es nuestra excepción personalizada requerida por la rúbrica
    public class ProyectoException : Exception
    {
        public ProyectoException(string message) : base(message) { }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GestionProyectos.Common;

namespace GestionProyectos.DataAccess
{
    public class DataContext
    {
        // Definimos las rutas automáticas donde se crearán los archivos JSON en la carpeta de ejecución 
        private readonly string rutaProyectos = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "proyectos.json");
        private readonly string rutaTareas = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tareas.json");

        #region Persistencia de Proyectos

        // Lee el archivo JSON y lo convierte en una lista de objetos Proyecto
        public List<Proyecto> ObtenerProyectos()
        {
            try
            {
                if (!File.Exists(rutaProyectos))
                    return new List<Proyecto>(); // Si no existe el archivo, devuelve una lista vacía

                string json = File.ReadAllText(rutaProyectos);
                return JsonSerializer.Deserialize<List<Proyecto>>(json) ?? new List<Proyecto>();
            }
            catch (Exception ex)
            {
                throw new Exception("Error técnico al leer el archivo de proyectos JSON.", ex);
            }
        }

        // Toma la lista de proyectos de la memoria y la escribe en el archivo JSON
        public void GuardarProyectos(List<Proyecto> proyectos)
        {
            try
            {
                string json = JsonSerializer.Serialize(proyectos, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(rutaProyectos, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Error técnico al guardar el archivo de proyectos JSON.", ex);
            }
        }

        #endregion

        #region Persistencia de Tareas

        // Lee el archivo JSON y lo convierte en una lista de objetos Tarea
        public List<Tarea> ObtenerTareas()
        {
            try
            {
                if (!File.Exists(rutaTareas))
                    return new List<Tarea>();

                string json = File.ReadAllText(rutaTareas);
                return JsonSerializer.Deserialize<List<Tarea>>(json) ?? new List<Tarea>();
            }
            catch (Exception ex)
            {
                throw new Exception("Error técnico al leer el archivo de tareas JSON.", ex);
            }
        }

        // Toma la lista de tareas de la memoria y la escribe en el archivo JSON
        public void GuardarTareas(List<Tarea> tareas)
        {
            try
            {
                string json = JsonSerializer.Serialize(tareas, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(rutaTareas, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Error técnico al guardar el archivo de tareas JSON.", ex);
            }
        }

        #endregion
    }
}
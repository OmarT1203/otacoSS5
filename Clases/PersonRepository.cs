using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using otacoSS5.Modelos;
using SQLite;

namespace otacoSS5.Clases
{
    public class PersonRepository
    {
        string ruta; //nulo
        private SQLiteConnection conn;
        public string mensaje {  get; set; }
        private void init()
        {
            if(conn is not null)
                return;
            conn = new(ruta);
            conn.CreateTable<Persona>();
        }
        public PersonRepository(string path)
        {
            ruta = path; //asigno valor
        }

        public void AddNewPerson(string nombre)
        {
            int result = 0;
            try
            {
                init();
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Nombre requerido");
                Persona persona = new() { Name = nombre};
                result = conn.Insert(persona);//
                mensaje = string.Format("Dato Ingresado");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error" + ex.Message);
            }
        }

        public List<Persona> GetAllPeople()
        {
            try
            {
                init(); //listar todas las personas
                return conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                mensaje = string.Format ("Error" + ex.Message);
            }
            return new List<Persona>();//lista con los datos
        }

        public void DeletePerson(int id)
        {
            try
            {
                init();
                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
                if (persona != null)
                {
                    conn.Delete(persona);
                    mensaje = "Persona eliminada correctamente.";
                }
                else
                {
                    mensaje = "Persona no encontrada.";
                }
            }
            catch (Exception ex)
            {
                mensaje = "Error al eliminar: " + ex.Message;
            }
        }

        public void UpdatePerson(int id, string nuevoNombre)
        {
            try
            {
                init();
                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
                if (persona != null)
                {
                    persona.Name = nuevoNombre;
                    conn.Update(persona);
                    mensaje = "Persona actualizada correctamente.";
                }
                else
                {
                    mensaje = "Persona no encontrada.";
                }
            }
            catch (Exception ex)
            {
                mensaje = "Error al actualizar: " + ex.Message;
            }
        }


    }
}

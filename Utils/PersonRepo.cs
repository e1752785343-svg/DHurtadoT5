using DHurtadoT5.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DHurtadoT5.Utils
{
    public class PersonRepo
    {
        string dbRuta;
        private SQLiteConnection conn;
        public string mensaje {  get; set; }

        public void init()
        {
            if (conn is not null)
                return;
            conn = new(dbRuta);
            conn.CreateTable<Persona>();
        }

        public PersonRepo(string ruta)
        {
            dbRuta= ruta;
        }

        //CRUD
        public void AddNewPerson(string _nombre) 
        {
            int result = 0;
            try
            //INSERTAR
            {
                init();
                if (string.IsNullOrEmpty(_nombre))
                    throw new Exception("El nombre es Requerido");
                Persona person = new() { Nombre= _nombre };
                result= conn.Insert(person);
                mensaje = string.Format("Dato Ingresado correctamente"+" "+ result +" "+ _nombre);

            }
            catch (Exception ex)
            {

               mensaje= string.Format("Error: "+ ex.Message);
            }
        }

        //MOSTRAR

        public List<Persona> GetAllPeople()
        {
            try
            {
                init();
                return conn.Table<Persona>().ToList();

            }
            catch (Exception ex)
            {

                mensaje = string.Format("Error: " + ex.Message);
            }
            return new List<Persona>();
        }

        //DELETE

        public string DeletePersona(int id)
        {
            try
            {
                init(); // Inicializa la conexión
                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
                if (persona != null)
                {
                    conn.Delete(persona);
                    return "Persona eliminada correctamente.";
                }
                else
                {
                    return "No se encontró la persona con ese ID.";
                }
            }
            catch (Exception ex)
            {
                return "Error al eliminar: " + ex.Message;
            }
        }

        //UPDATE

        public string UpdatePersona(Persona persona)
        {
            try
            {
                init(); // Inicializa la conexión
                if (persona.Id != 0)
                {
                    conn.Update(persona);
                    return "Persona actualizada correctamente.";
                }
                else
                {
                    return "ID inválido para actualizar.";
                }
            }
            catch (Exception ex)
            {
                return "Error al actualizar: " + ex.Message;
            }
        }

    }
}

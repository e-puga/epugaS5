using epugaS5.Modelos;
using SQLite;

namespace epugaS5.Clases
{
    public class PersonaRepository
    {
        string ruta;
        private SQLiteConnection conn;
        public string mensaje { get; set; }

        private void init()
        {
            if (conn is not null)
                return;

            conn = new(ruta);
            conn.CreateTable<Persona>();
        }

        public PersonaRepository(string path)
        {
            ruta = path; //Asigno un valor que llega desde la otra clase
        }

        //CREATE
        public void AddNewPersona(string nombre)
        {
            int result = 0;
            try
            {
                init();
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Nombre requerido");

                // Verificar si ya existe una persona con el mismo nombre
                var existe = conn.Table<Persona>().Any(p => p.Name.ToLower() == nombre.ToLower());
                if (existe)
                    throw new Exception("Ya existe una persona con ese nombre.");

                Persona persona = new() { Name = nombre };

                result = conn.Insert(persona);
                mensaje = string.Format("¡Registro ingresado correctamente! Presiona 'Listar Personas' para refrescar la lista.");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error: " + ex.Message);
            }
        }

        //LEER
        public List<Persona> GetAllPeople()
        {
            try
            {
                init(); //Listar todas las personas
                return conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error " + ex.Message);
            }

            return new List<Persona>();

        }

        //UPDATE
        public void UpdatePersona(Persona persona)
        {
            int result = 0;
            try
            {
                init();
                if (persona == null)
                    throw new Exception("Datos requeridos");

                result = conn.Update(persona);
                mensaje = string.Format("¡Registro actualizado correctamente! Presiona 'Listar Personas' para refrescar la lista.");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error " + ex.Message);
            }
        }


        //DELETE
        public void DeletePersona(Persona persona)
        {
            int result = 0;
            try
            {
                init();
                if (persona == null)
                    throw new Exception("Datos requerido");

                result = conn.Delete(persona);
                mensaje = string.Format("¡Registro eliminado correctamente! Presiona 'Listar Personas' para refrescar la lista.");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error " + ex.Message);
            }

        }
    }
}

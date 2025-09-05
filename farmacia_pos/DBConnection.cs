using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySqlConnector;

// El namespace es como el "apellido" de tu código, para organizarlo.
namespace farmacia_pos // Asegúrate que este sea el nombre correcto de tu proyecto.
{
    // La clase es el contenedor principal para nuestra lógica de conexión.
    public class DBConnection
    {
        // Esta línea define una variable (la cadena de conexión) DENTRO de la clase.
        private const string ConnectionString = 
            "Server=localhost;Port=3306;Database=farmacia_pos;Uid=root;Pwd=1342;";

        // Este es un método (una acción) que también está DENTRO de la clase.
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}

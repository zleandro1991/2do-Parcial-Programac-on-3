using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;
using _2doParcialProgramacion3;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

string connString = config.GetConnectionString("DefaultConnection");

Console.WriteLine("Ingrese N (tamaño del tablero):");
int n = int.Parse(Console.ReadLine() ?? "0");
Console.WriteLine("Ingrese X inicial:");
int x = int.Parse(Console.ReadLine() ?? "0");
Console.WriteLine("Ingrese Y inicial:");
int y = int.Parse(Console.ReadLine() ?? "0");

// Instanciamos el simulador
var dron = new SimuladorDron(n, n * n);

if (dron.Resolver(x, y, 1))

{
    Console.WriteLine("¡Recorrido encontrado! Guardando en base de datos...");
    
    // PERSISTENCIA (Sin foreach, usando while)
    using (var conn = new NpgsqlConnection(connString))
    {
        conn.Open();
        using (var trans = conn.BeginTransaction())
        {
            // 1. Insertar Cabecera
            var cmdMaster = new NpgsqlCommand(
                "INSERT INTO tb_master_control (tamano_n, coordenada_x, coordenada_y) VALUES (@n, @x, @y) RETURNING id", conn);
            cmdMaster.Parameters.AddWithValue("n", n);
            cmdMaster.Parameters.AddWithValue("x", x);
            cmdMaster.Parameters.AddWithValue("y", y);
            int masterId = (int)cmdMaster.ExecuteScalar();

            // 2. Insertar Detalle usando while (para evitar el foreach prohibido)
            // Asumimos que tienes una propiedad pública que expone los movimientos en SimuladorDron
            var movs = dron.ObtenerMovimientos(); 
            int i = 0;
            while (i < movs.Count)
            {
                int pasoReal = i + 1;
                int etiquetaOfuscada = (pasoReal % 2 == 0) ? (pasoReal * 2) : -pasoReal;
                var m = movs[i];
                var cmdDet = new NpgsqlCommand(
                    "INSERT INTO tb_det_log (master_control_id, etiqueta_paso, coordenada_x, coordenada_y) VALUES (@mid, @paso, @cx, @cy)", conn);
                cmdDet.Parameters.AddWithValue("mid", masterId);
                cmdDet.Parameters.AddWithValue("paso", etiquetaOfuscada);
                cmdDet.Parameters.AddWithValue("cx", m.x);
                cmdDet.Parameters.AddWithValue("cy", m.y);
                cmdDet.ExecuteNonQuery();
                i++;
            }
            trans.Commit();
            Console.WriteLine("Persistencia exitosa.");
        }
    }
}
else
{
    Console.WriteLine("No se encontró solución.");
}




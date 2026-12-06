
using Microsoft.Data.SqlClient;
using System.Data;
using DSW1_T2_TOUZET_CHRISTIAN.Models;

namespace DSW1_T2_TOUZET_CHRISTIAN.Repositories
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly IConfiguration _configuration;

        public VehiculoRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // 1. LISTAR VEHICULOS
        public List<Vehiculo> ListarVehiculos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_ListarVehiculos", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Vehiculo
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Placa = dr["Placa"].ToString()!,
                                Marca = dr["Marca"].ToString()!,
                                Modelo = dr["Modelo"].ToString()!,
                                Anio = Convert.ToInt32(dr["Anio"]),
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Estado = dr["Estado"].ToString()!
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // 2. REGISTRAR VEHICULO
        public int RegistrarVehiculo(Vehiculo vehiculo)
        {
            int id;

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_RegistrarVehiculo", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                    cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                    cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                    cmd.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                    cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                    cn.Open();

                    id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return id;
        }

        // 3. ACTUALIZAR VEHICULO
        public bool ActualizarVehiculo(Vehiculo vehiculo)
        {
            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_ActualizarVehiculo", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", vehiculo.Id);
                    cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                    cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                    cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                    cmd.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                    cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                    cn.Open();

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        // 4. ELIMINAR VEHICULO
        public bool EliminarVehiculo(int id)
        {
            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_EliminarVehiculo", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", id);

                    cn.Open();

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        // 5. BUSCAR VEHICULOS POR MARCA Y MODELO
        public List<Vehiculo> BuscarVehiculos(string marca, string modelo)
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_BuscarVehiculos", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Marca",
                        string.IsNullOrWhiteSpace(marca) ? DBNull.Value : marca);

                    cmd.Parameters.AddWithValue("@Modelo",
                        string.IsNullOrWhiteSpace(modelo) ? DBNull.Value : modelo);

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Vehiculo
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Placa = dr["Placa"].ToString()!,
                                Marca = dr["Marca"].ToString()!,
                                Modelo = dr["Modelo"].ToString()!,
                                Anio = Convert.ToInt32(dr["Anio"]),
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Estado = dr["Estado"].ToString()!
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // 6. CONSULTAR DETALLE DE VEHICULO
        public Vehiculo? DetalleVehiculo(int id)
        {
            Vehiculo? vehiculo = null;

            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_DetalleVehiculo", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            vehiculo = new Vehiculo
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Placa = dr["Placa"].ToString()!,
                                Marca = dr["Marca"].ToString()!,
                                Modelo = dr["Modelo"].ToString()!,
                                Anio = Convert.ToInt32(dr["Anio"]),
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Estado = dr["Estado"].ToString()!
                            };
                        }
                    }
                }
            }

            return vehiculo;
        }

        // 7. RESERVAR VEHICULO
        public bool ReservarVehiculo(int id)
        {
            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_ReservarVehiculo", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    cn.Open();

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        // 8. FINALIZAR RESERVA
        public bool FinalizarReserva(int id)
        {
            using (SqlConnection cn = new SqlConnection(
                _configuration.GetConnectionString("ConexionVehiculos")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_FinalizarReserva", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    cn.Open();

                    return cmd.ExecuteScalar() != null;
                }
            }
        }
    }
}

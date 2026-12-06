using DSW1_T2_TOUZET_CHRISTIAN.Models;

namespace DSW1_T2_TOUZET_CHRISTIAN.Repositories
{
    public interface IVehiculoRepository
    {
        List<Vehiculo> ListarVehiculos();

        int RegistrarVehiculo(Vehiculo vehiculo);

        bool ActualizarVehiculo(Vehiculo vehiculo);

        bool EliminarVehiculo(int id);

        List<Vehiculo> BuscarVehiculos(string marca, string modelo);

        Vehiculo? DetalleVehiculo(int id);

        bool ReservarVehiculo(int id);

        bool FinalizarReserva(int id);
    }
}
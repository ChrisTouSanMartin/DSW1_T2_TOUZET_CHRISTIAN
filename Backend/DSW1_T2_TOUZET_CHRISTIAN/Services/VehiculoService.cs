
using DSW1_T2_TOUZET_CHRISTIAN.Models;
using DSW1_T2_TOUZET_CHRISTIAN.Repositories;

namespace DSW1_T2_TOUZET_CHRISTIAN.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoRepository _vehiculoRepository;

        public VehiculoService(IVehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        // 1. LISTAR VEHICULOS
        public List<Vehiculo> ListarVehiculos()
        {
            return _vehiculoRepository.ListarVehiculos();
        }

        // 2. REGISTRAR VEHICULO
        public int RegistrarVehiculo(Vehiculo vehiculo)
        {
            return _vehiculoRepository.RegistrarVehiculo(vehiculo);
        }

        // 3. ACTUALIZAR VEHICULO
        public bool ActualizarVehiculo(Vehiculo vehiculo)
        {
            return _vehiculoRepository.ActualizarVehiculo(vehiculo);
        }

        // 4. ELIMINAR VEHICULO
        public bool EliminarVehiculo(int id)
        {
            return _vehiculoRepository.EliminarVehiculo(id);
        }

        // 5. BUSCAR VEHICULOS
        public List<Vehiculo> BuscarVehiculos(string marca, string modelo)
        {
            return _vehiculoRepository.BuscarVehiculos(marca, modelo);
        }

        // 6. CONSULTAR DETALLE
        public Vehiculo? DetalleVehiculo(int id)
        {
            return _vehiculoRepository.DetalleVehiculo(id);
        }

        // 7. RESERVAR VEHICULO
        public bool ReservarVehiculo(int id)
        {
            return _vehiculoRepository.ReservarVehiculo(id);
        }

        // 8. FINALIZAR RESERVA
        public bool FinalizarReserva(int id)
        {
            return _vehiculoRepository.FinalizarReserva(id);
        }
    }
}

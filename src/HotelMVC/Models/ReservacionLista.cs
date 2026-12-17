namespace HotelMVC.Models
{
    public class ReservacionLista
    {
        public int IdReservacion { get; set; }

        public string Cliente { get; set; } = "";

        public string Empleado { get; set; } = "";

        public string Hotel { get; set; } = "";

        public int NumeroHabitacion { get; set; }

        public string FechaEntrada { get; set; } = "";

        public string FechaSalida { get; set; } = "";

        public string Estado { get; set; } = "";

        public decimal PrecioNoche { get; set; }

        public int CantidadNoches { get; set; }

        public decimal Subtotal { get; set; }
    }
}
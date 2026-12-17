namespace HotelMVC.Models
{
    public class Reservacion
    {
        public int IdReservacion { get; set; }

        public int IdCliente { get; set; }

        public int IdEmpleado { get; set; }

        public int IdHotel { get; set; }

        public int IdHabitacion { get; set; }

        public DateTime FechaEntrada { get; set; }

        public DateTime FechaSalida { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = "";

        public string Comentarios { get; set; } = "";
    }
}
namespace HotelMVC.Models
{
    public class HabitacionDisponible
    {
        public int IdHabitacion { get; set; }

        public string Hotel { get; set; } = "";

        public string TipoHabitacion { get; set; } = "";

        public decimal PrecioBase { get; set; }

        public int NumeroHabitacion { get; set; }

        public int Piso { get; set; }

        public string Estado { get; set; } = "";
    }
}
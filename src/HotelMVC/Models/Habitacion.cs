namespace HotelMVC.Models
{
    public class Habitacion
    {
        public int IdHabitacion { get; set; }

        public int IdHotel { get; set; }

        public int IdTipoHabitacion { get; set; }

        public int NumeroHabitacion { get; set; }

        public int Piso { get; set; }

        public string Estado { get; set; } = "";
    }
}
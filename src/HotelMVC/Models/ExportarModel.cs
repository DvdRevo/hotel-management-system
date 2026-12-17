namespace HotelMVC.Models
{
    /// <summary>
    /// Model that represents the export options selected by the user
    /// on the export screen.
    /// </summary>
    public class ExportarModel
    {
        /// <summary>
        /// File format selected by the user: "csv" or "txt"
        /// </summary>
        public string Formato { get; set; } = "csv";

        /// <summary>
        /// List of table names selected by the user via checkboxes
        /// </summary>
        public List<string> TablasSeleccionadas { get; set; } = new List<string>();

        /// <summary>
        /// List of all available table names loaded from the database
        /// Used to populate the checkboxes on the view
        /// </summary>
        public List<string> TablasDisponibles { get; set; } = new List<string>();
    }
}

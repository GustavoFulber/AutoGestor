namespace Dominio.DTOs
{
    public class ResumoMensalDto
    {
        public int Mes { get; set; }
        public int Ano { get; set; }
        public decimal TotalEntradas { get; set; }
        public decimal TotalSaidas { get; set; }
        public decimal Saldo { get; set; }
    }
}

namespace CadastroEventos.Models
{
    public class Evento
    {
        public string? Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int NumeroParticipantes { get; set; }
        public string? Local { get; set; }
        public double CustoPorParticipante { get; set; }

        public int DuracaoDias
        {
            get
            {
                TimeSpan duracao = DataFim - DataInicio;
                return duracao.Days;
            }
        }

        public double CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante * DuracaoDias;
            }
        }
    }
}

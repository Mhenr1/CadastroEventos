namespace CadastroEventos.Models
{
    public class Evento
    {
      
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        public int DuracaoEvento 
        { 
            get 
            {
                return (DataFim - DataInicio).Days +1;
            }
        }
        public Localidade Local { get; set; }
        public int QuantidadeParticipantes { get; set; }
        public double CustoParticipante { get; set; }
        public double CustoTotal 
        { 
            get 
            { 
                return QuantidadeParticipantes * CustoParticipante; 
            }
        }
    }
}

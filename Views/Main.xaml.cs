using CadastroEventos.Models;


namespace CadastroEventos.Views;

public partial class Main : ContentPage
{
	App PropriedadesApp;

    public Main()
	{
		InitializeComponent();
        PropriedadesApp = (App)Application.Current;
        pck_localidade.ItemsSource = PropriedadesApp.listaLocalidade;

        data_inicio.MinimumDate = DateTime.Now.AddDays(3);
        data_inicio.MaximumDate = DateTime.Now.AddMonths(6);
        data_fim.MinimumDate = data_inicio.Date;
        data_fim.MaximumDate = data_inicio.MaximumDate;

    }

    private void pck_localidade_Selected(object sender, EventArgs e)
    {


        if (pck_localidade.SelectedItem is Models.Localidade selecionado)
        {
           label_endereco.Text = $"{selecionado.Endereco}, {selecionado.Numero}\nCEP: {selecionado.CEP}";
          
        }
    }
    private async void Btn_comfirma(object sender, EventArgs e)
    {
        try {

           Evento evento = new()
           {
                Nome = evento_desc.Text,
                DataInicio = data_inicio.Date,
                DataFim = data_fim.Date,
                Local = (Localidade)pck_localidade.SelectedItem ,
                QuantidadeParticipantes = int.Parse(num_participantes.Text),
                CustoParticipante = double.Parse(custo_participante.Text)
           };

            await Navigation.PushAsync(new EventoInfos()
            {
                BindingContext = evento
            });
        }
        catch (Exception ex)
        {
           await DisplayAlert("Erro", ex.Message, "OK");
            return;
        }
    }
    public void alteracaoData()
    {
        data_fim.MinimumDate = data_inicio.Date;
        var duracao = data_fim.Date.Subtract(data_inicio.Date.AddDays(-1));
       
        var plural = duracao.Days != 1? "s":"";
        duracao_evento.Text = $"Duração do evento {duracao.Days} dia{plural}";
    }
    private void data_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        alteracaoData();     
    }

    private void data_fim_DateSelected(object sender, DateChangedEventArgs e)
    {
        alteracaoData();
    }

    private void num_participantes_TextChanged(object sender, TextChangedEventArgs e)
    {
        string somenteNumeros = new string(e.NewTextValue.Where(char.IsDigit).ToArray());
        ((Entry)sender).Text = somenteNumeros;
    }

    private void custo_participante_TextChanged(object sender, TextChangedEventArgs e)
    {
        string somenteNumeros = new string(e.NewTextValue.Where(char.IsDigit).ToArray());

        double moeda = 0;

        if (double.TryParse(somenteNumeros, out double valorNumerico))
        {
            moeda = valorNumerico / 100;
        }
        ((Entry)sender).Text = moeda.ToString("N2");

    }
}
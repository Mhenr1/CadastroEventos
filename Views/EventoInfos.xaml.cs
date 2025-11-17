using CadastroEventos.Models;

namespace CadastroEventos.Views;

public partial class EventoInfos : ContentPage
{
	public EventoInfos()
	{
		InitializeComponent();
		var dadosEvento = BindingContext as Evento;

		
	}
}
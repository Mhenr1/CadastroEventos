using CadastroEventos.Models;

namespace CadastroEventos
{
    public partial class App : Application
    {
        public List<Localidade> listaLocalidade = new List<Localidade>
        {
            new (){ ID=0, Espaco="Centro de Convenções", CEP="12345-678", Numero="130" , Endereco="Rua das Flores"},
            new (){ ID=1, Espaco="Hotel Luxor", CEP="23456-789", Numero="276" , Endereco="Rua Nossa Senhora"},
            new (){ ID=2, Espaco="Auditório Central", CEP="34567-890", Numero="534", Endereco = "Avenida Principal" },
            new (){ ID=3, Espaco="Centro Empresarial", CEP="45678-901", Numero="40" , Endereco= "Travessa Ilha Grande"}
        };
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.Main());
          
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {

            var window = base.CreateWindow(activationState);
            window.Width = 400;
            window.Height = 600;
            return window;
        }
    }
}
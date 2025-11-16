using CadastroEventos.Models;

namespace CadastroEventos.Views
{
    public partial class MainPage : ContentPage
    {
        private Evento evento;

        public MainPage()
        {
            InitializeComponent();

            evento = new Evento();
            BindingContext = evento;
        }

        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ResumoPage(evento));
        }
    }
}



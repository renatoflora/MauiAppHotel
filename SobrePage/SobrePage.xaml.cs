using Microsoft.Maui.Controls;
using System.Threading.Tasks;

namespace MauiAppHotel
{
    public partial class SobrePage : ContentPage
    {
        public SobrePage()
        {
            InitializeComponent();
            ExibirMensagemAsync();
        }

        private async Task ExibirMensagemAsync()
        {
            await DisplayAlert("Mensagem", "Você clicou no botão!", "OK");
        }
    }
}
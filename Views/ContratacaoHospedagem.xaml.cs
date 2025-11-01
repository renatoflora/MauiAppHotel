using System;
using Microsoft.Maui.Controls;

namespace MauiAppHotel.Views
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        // Adicione estas linhas para declarar os controles lblAdultos e lblCriancas
        private Label lblAdultos;
        private Label lblCriancas;

        public ContratacaoHospedagem()
        {
            InitializeComponent();

            // Inicialize os controles, assumindo que eles existem no XAML com x:Name
            lblAdultos = this.FindByName<Label>("lblAdultos");
            lblCriancas = this.FindByName<Label>("lblCriancas");
        }

        private void OnAdultosValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblAdultos.Text = e.NewValue.ToString();
        }

        private void OnCriancasValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblCriancas.Text = e.NewValue.ToString();
        }

        private void OnSobreClicked(object sender, EventArgs e)
        {
            // Seu código existente para o botão "Sobre"
            Navigation.PushAsync(new SobrePage());
        }
    }
}
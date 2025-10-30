using Microsoft.Maui.Controls;


namespace NavegarEntreTelas.Views
{
     public partial class HomePage : ContentPage
     {
     
        public HomePage()
        {
            InitializeComponent();
        
        }
        
        private async void IrParaDetalhesClicked
            (object sender, EventArgs e)
        {
            var texto = MensagemEntry?.Text?.Trim();
                
            if (string.IsNullOrEmpty(texto))
            {
                texto = "Nenhuma mensagem foi digitada!";
            }

            await Shell.Current.GoToAsync(nameof(Detalhes), new Dictionary<string, object>
            {
                ["mensagem "] = texto
            });

        }
     }
}
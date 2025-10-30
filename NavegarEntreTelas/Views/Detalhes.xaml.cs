namespace NavegarEntreTelas.Views
{

    public partial class Detalhes : ContentPage, IQueryAttributable
    {

        public Detalhes()
        {
            InitializeComponent();
        }


        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("mensagem", out var valor) && valor is string texto && !string.IsNullOrWhiteSpace(texto))
            {
                MensagemLabel.Text = $"Mensagem recebida:`{texto}";
            }
            else
            {
                MensagemLabel.Text = "Nenhuma mensagem foi recebida!";
            }
        }

        
    }
}

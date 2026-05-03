namespace mauiAPPJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;

            string jogadorAtual = vez;
            btn.Text = jogadorAtual;
            vez = vez == "X" ? "O" : "X";

            if (VerificarVitoria(jogadorAtual))
            {
                DisplayAlert("Parabéns!", $"Jogador {jogadorAtual} venceu!", "OK");
                zerar();
                return;
            }

            if (!btn10.IsEnabled && !btn11.IsEnabled && !btn12.IsEnabled &&
                !btn20.IsEnabled && !btn21.IsEnabled && !btn22.IsEnabled &&
                !btn30.IsEnabled && !btn31.IsEnabled && !btn32.IsEnabled)
            {
                DisplayAlert("Empate!", "O jogo terminou em empate!", "OK");
                zerar();
            }
        }

        bool VerificarVitoria(string v)
        {
            return
                (btn10.Text == v && btn11.Text == v && btn12.Text == v) ||
                (btn20.Text == v && btn21.Text == v && btn22.Text == v) ||
                (btn30.Text == v && btn31.Text == v && btn32.Text == v) ||
                (btn10.Text == v && btn20.Text == v && btn30.Text == v) ||
                (btn11.Text == v && btn21.Text == v && btn31.Text == v) ||
                (btn12.Text == v && btn22.Text == v && btn32.Text == v) ||
                (btn10.Text == v && btn21.Text == v && btn32.Text == v) ||

                (btn12.Text == v && btn21.Text == v && btn30.Text == v);
        }

        void zerar()
        {
            btn10.Text = ""; btn11.Text = ""; btn12.Text = "";
            btn10.IsEnabled = true; btn11.IsEnabled = true; btn12.IsEnabled = true;

            btn20.Text = ""; btn21.Text = ""; btn22.Text = "";
            btn20.IsEnabled = true; btn21.IsEnabled = true; btn22.IsEnabled = true;

            btn30.Text = ""; btn31.Text = ""; btn32.Text = "";
            btn30.IsEnabled = true; btn31.IsEnabled = true; btn32.IsEnabled = true;
        }
    }
}
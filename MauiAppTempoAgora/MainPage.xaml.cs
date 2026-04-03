using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }


     
        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(txt_cidade.Text))
                {

                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null) 
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                            $"Longitude {t.lat} \n" +
                            $"Nascer do sol {t.sunrise} \n" +
                            $"Por do Sol {t.sunset} \n" +
                            $"Temp Max {t.temp_max} \n" +
                            $"Temp Min {t.temp_min} \n" +
                            $"Visibilidade {t.visibility} \n" +
                            $"Descrição {t.description} \n" +
                            $"Velocidade {t.speed} \n";

                        lbl_res.Text = dados_previsao;
                    }
                    else 
                    {
                        lbl_res.Text = "Sem dados de previsão";
                    }



                }
                else
                {
                    lbl_res.Text = "cidade não encontrada";
                }




            }catch(Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "Ok");
              
            }
        }
    }
}

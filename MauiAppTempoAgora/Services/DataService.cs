using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System.Drawing;
using System.Net;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;

            string chave = "6135072afe7f6cec1537d5cb08a5a1a2";
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                $"q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient()) 
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.IsSuccessStatusCode) 
                { 
                  string json = await resp.Content.ReadAsStringAsync();

                  var rascunho = JObject.Parse(json);

                    DateTime time = new();
                    DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                    DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();


                    t = new()
                    {
                        lat = (double)rascunho["coord"]["lat"],
                        lon = (double)rascunho["coord"]["lon"],
                        description = (string)rascunho["weather"][0]["description"],
                        main = (string)rascunho["weather"][0]["main"],
                        temp_min = (double)rascunho["main"][0]["temp_min"],
                        temp_max = (double)rascunho["main"][0]["temp_max"],
                        speed = (double)rascunho["wind"]["speed"],
                        visibility = (int)rascunho["visibility"],
                        sunrise = sunrise.ToString(),
                        sunset = sunrise.ToString()
                       

                    }; // fecha objeto do tempo
                  


                }// fecha if se os status do servidor foi de sucesso

            }// fecha laço using
            

            return t;

        }

        public async void  FazerRequisicaoSeguraAsync()
        {
            NetworkAccess accessType = Connectivity.Current.NetworkAccess;

            if (accessType != NetworkAccess.Internet)
            {
                await Application.Current.MainPage.DisplayAlertAsync("Sem Conexão","Parece que você está offline. Verifique sua rede e tente novamente.","OK");
                return;
            }

            using HttpClient client = new HttpClient();

            try
            {
                HttpResponseMessage response = await client.GetAsync("https://api.exemplo.com/dados");

                if (response.IsSuccessStatusCode)
                {
                    string conteudo = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    await TratarErroPorStatusCode(response.StatusCode);
                }
            }
            catch (HttpRequestException)
            {
                await Application.Current.MainPage.DisplayAlertAsync("Erro de Rede","Não foi possível alcançar o servidor. Tente novamente mais tarde.","OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async Task TratarErroPorStatusCode(HttpStatusCode statusCode)
        {
            string mensagem = statusCode switch
            {
                HttpStatusCode.NotFound => "O recurso solicitado não foi encontrado (404).",
                HttpStatusCode.Unauthorized => "Você não tem autorização para acessar este recurso (401).",
                HttpStatusCode.InternalServerError => "O servidor está passando por instabilidades (500).",
                _ => $"Ocorreu um erro inesperado. Código: {(int)statusCode}"
            };

            await Application.Current.MainPage.DisplayAlertAsync("Erro na Requisição", mensagem, "OK");
        }
      
            public DataService()
        {
            

            Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
        }

        private async void OnConnectivityChanged(object sender, ConnectivityChangedEventArgs e)
        {
            if (e.NetworkAccess != NetworkAccess.Internet)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlertAsync("Atenção", "Sua conexão com a internet caiu!", "OK");
                });
            }
        }

        private async Task DisplayAlertAsync(string v1, string v2, string v3)
        {
            throw new NotImplementedException();
        }
    }
}

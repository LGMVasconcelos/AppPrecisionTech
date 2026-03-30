using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using AppPrecisionTech.Models;
using AppNuvem.Controller;
using System.ComponentModel;

namespace AppPrecisionTech
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PageCadastrar : ContentPage
    {
        public PageCadastrar()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Clicked(object sender, EventArgs e)
        {
            string status = "";
            if (pStatus.SelectedItem != null)
            {
                status = pStatus.SelectedItem.ToString();
            }
            if (MySQLCon.CampoVazio(Convert.ToInt32(txtMaquinaId.Text), Convert.ToInt32(txtPecasBoas.Text), Convert.ToInt32(txtPecasDefeituosas.Text), status))
            {
                DisplayAlert("Erro", "Preencha todos os campos!", "OK");
                LimparCampos();
                return;
            }
            string itemStatus = pStatus.SelectedItem.ToString();

            MySQLCon.CadastrarRegistroProducao(new Models.RegistroProducao
            {
                maquina_id = Convert.ToInt32(txtMaquinaId.Text),
                pecas_boas = Convert.ToInt32(txtPecasBoas.Text),
                pecas_defeituosas = Convert.ToInt32(txtPecasDefeituosas.Text),
                status = itemStatus
            });
            DisplayAlert("Sucesso", "Cadastro realizado com sucesso!", "OK");
            Navigation.PushAsync(new PageListar());
        }
        public void LimparCampos()
        {
            txtMaquinaId.Text = string.Empty;
            txtPecasBoas.Text = string.Empty;
            txtPecasDefeituosas.Text = string.Empty;
            pStatus.SelectedItem = null;
        }
    }
}
using AppNuvem.Controller;
using AppPrecisionTech.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace AppPrecisionTech
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PageUpDel : ContentPage
    {
        public RegistroProducao registroProducao;
        public PageUpDel()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            BindingContext = this.registroProducao;
            txtMaquinaId.Text = registroProducao.maquina_id.ToString();
            txtPecasBoas.Text = registroProducao.pecas_boas.ToString();
            txtPecasDefeituosas.Text = registroProducao.pecas_defeituosas.ToString();
            string itemStatus = registroProducao.status.ToString();
            if (itemStatus == "Operando")
            {
                pStatus.SelectedIndex = 0;
            }
            else
            {
                pStatus.SelectedIndex = 1;
            }
        }
        private void btnAtualizar_Clicked(object sender, EventArgs e)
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

            MySQLCon.EditarRegistroProducao(registroProducao.id, Convert.ToInt32(txtMaquinaId.Text), Convert.ToInt32(txtPecasBoas.Text), Convert.ToInt32(txtPecasDefeituosas.Text), itemStatus);
        }

        private void btnExcluir_Clicked(object sender, EventArgs e)
        {
            if (registroProducao.id != 0)
            {
                MySQLCon.ExcluirRegistroProducao(registroProducao);
                DisplayAlert("Sucesso", "Cadastro excluído com sucesso!", "OK");
                Navigation.PopAsync();
            }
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
using AppNuvem.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using AppPrecisionTech.Models;

namespace AppPrecisionTech
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PageListar : ContentPage
    {
        protected override void OnAppearing()
        {
            base.OnAppearing();
            lsvRegistroProducao.ItemsSource = MySQLCon.ListaRegistroProducao();
        }
        void NavegarRegistroProducao(RegistroProducao registroProducao)
        {
            PageUpDel upDel = new PageUpDel();
            upDel.registroProducao = registroProducao;
            Navigation.PushAsync(upDel);
        }
        public PageListar()
        {
            InitializeComponent();
        }

        private void lsvRegistroProducao_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
                NavegarRegistroProducao(e.SelectedItem as RegistroProducao);
        }

        private void btnNovo_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new PageCadastrar());

        }
    }
}
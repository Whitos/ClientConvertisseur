using ClientCOnvertisseurV1.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using ClientConvertisseurV1.Models;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ClientCOnvertisseurV1.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ConvertisseurEuroPage : Page, INotifyPropertyChanged
    {
        #region Properties

        private double montantEuro;

        public double MontantEuro
        {
            get { return montantEuro; }
            set { montantEuro = value; }
        }

        private double montantDevise;
        public double MontantDevise
        {
            get { return montantDevise; }
            set
            {
                montantDevise = value; 
                OnPropertyChanged(nameof(MontantDevise));  // Mise a jour de la vue 
            }
        }

        private Devise deviseSelectionnee;

        public Devise DeviseSelectionnee
        {
            get { return deviseSelectionnee; }
            set 
            { 
                deviseSelectionnee = value;
                OnPropertyChanged(nameof(DeviseSelectionnee));
            }
        }

        private ObservableCollection<Devise> devises;
        public ObservableCollection<Devise> Devises
        {
            get { return devises; }
            set 
            { 
                devises = value;
                OnPropertyChanged(nameof(Devises)); // Mise a jour de la vue 
            }
        }

        #endregion

        // Initialisation des champs non-nullables dans le constructeur
        public ConvertisseurEuroPage()
        {
            this.deviseSelectionnee = null!;
            this.devises = new ObservableCollection<Devise>();
            this.InitializeComponent();
            this.DataContext = this;
            GetDataOnLoadAsync();
        }

        private async void GetDataOnLoadAsync()
        {
            WSService service = new WSService("https://localhost:7032/api/");
            List<Devise> listeDevises = await service.GetDevisesAsync("Devises");
            if (listeDevises == null)
                MessageAsync("API non disponible !", "Erreur");
            else
                Devises = new ObservableCollection<Devise>(listeDevises);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler? handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        private void BtnConvertir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DeviseSelectionnee == null)
                    MessageAsync("Veuillez sélectionner une devise !", "Attention");
                else
                    MontantDevise = MontantEuro * DeviseSelectionnee.Taux;
            }
            catch (Exception)
            {
                MessageAsync("Erreur lors de la conversion !", "Erreur");
            }
        }

        private async void MessageAsync(string texte, string titre)
        {
            ContentDialog contentDialog = new ContentDialog
            {
                Title = titre,
                Content = texte,
                CloseButtonText = "Ok"
            };

            contentDialog.XamlRoot = this.Content.XamlRoot;
            await contentDialog.ShowAsync(); // OU  ContentDialogResult result = await contentDialog.ShowAsync();
        }

    }
}

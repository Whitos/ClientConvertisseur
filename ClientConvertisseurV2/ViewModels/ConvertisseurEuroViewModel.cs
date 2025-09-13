using ClientConvertisseurV2.Models;
using ClientCOnvertisseurV2.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientConvertisseurV2.ViewModels
{
    public class ConvertisseurEuroViewModel : ObservableObject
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
                OnPropertyChanged();  // Mise a jour de la vue 
            }
        }

        private Devise deviseSelectionnee;

        public Devise DeviseSelectionnee
        {
            get { return deviseSelectionnee; }
            set { deviseSelectionnee = value; }
        }

        private ObservableCollection<Devise> devises;
        public ObservableCollection<Devise> Devises
        {
            get { return devises; }
            set
            {
                devises = value;
                OnPropertyChanged(); // Mise a jour de la vue 
            }
        }
        public IRelayCommand BtnSetConversion { get; }

        #endregion

        // Constructeur
        public ConvertisseurEuroViewModel()
        {
            GetDataOnLoadAsync();
            // Boutons
            BtnSetConversion = new RelayCommand(ActionSetConversion);
        }   

        public async void GetDataOnLoadAsync()
        {
            WSService service = new WSService("https://localhost:7032/api/");
            List<Devise> listeDevises = await service.GetDevisesAsync("Devises");
            if (listeDevises == null)
                MessageAsync("API non disponible !", "Erreur");
            else
                Devises = new ObservableCollection<Devise>(listeDevises);
        }


        public void ActionSetConversion()
        {
            try
            {
                if (DeviseSelectionnee == null)
                    MessageAsync("Vous devez sélectionner une devise !", "Erreur");
                else
                    MontantDevise = MontantEuro * DeviseSelectionnee.Taux;
            }
            catch (Exception)
            {
                MessageAsync("Impossible de calculer le montant !", "Erreur");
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

            contentDialog.XamlRoot = App.MainRoot.XamlRoot;
            await contentDialog.ShowAsync(); // OU  ContentDialogResult result = await contentDialog.ShowAsync();
        }
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClientConvertisseurV2.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientConvertisseurV2.Models;

namespace ClientConvertisseurV2.ViewModels.Tests
{
    [TestClass()]
    public class ConvertisseurEuroViewModelTests
    {
        /// <summary> 
        /// Test constructeur. 
        /// </summary> 
        [TestMethod()]
        public void ConvertisseurEuroViewModelTest()
        {
            ConvertisseurEuroViewModel convertisseurEuro = new ConvertisseurEuroViewModel();
            Assert.IsNotNull(convertisseurEuro);
        }

        /// <summary> 
        /// Test GetDataOnLoadAsyncTest OK 
        /// </summary>        
        [TestMethod()]
        public void GetDataOnLoadAsyncTest_OK()
        {
            //Arrange 
            ConvertisseurEuroViewModel convertisseurEuro = new ConvertisseurEuroViewModel();
            //Act 
            convertisseurEuro.GetDataOnLoadAsync();
            //Assert 
            Assert.IsNotNull(convertisseurEuro.Devises);
        }

        /// <summary> 
        /// Test conversion OK 
        /// </summary> 
        [TestMethod()]
        public void ActionSetConversionTest()
        {
            //Arrange 
            //Création d'un objet de type ConvertisseurEuroViewModel
            ConvertisseurEuroViewModel convertisseurEuro = new ConvertisseurEuroViewModel();

            //Property MontantEuro = 100 (par exemple) 
            convertisseurEuro.MontantEuro = 100;
            //Création d'un objet Devise, dont Taux=1.07 
            var devise = new Devise { Taux = 1.07 };
            //Property DeviseSelectionnee = objet Devise instancié 
            convertisseurEuro.DeviseSelectionnee = devise;
            //Act 
            //Appel de la méthode ActionSetConversion 
            convertisseurEuro.ActionSetConversion();
            //Assert 
            //Assertion : MontantDevise est égal à la valeur espérée 107 
            Assert.AreEqual(107, convertisseurEuro.MontantDevise);
        }
    }
    }
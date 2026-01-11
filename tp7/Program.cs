using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace tp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] lesEntrees;
            string[] lesMois = { "janvier", "fevrier", "mars", "avril", "mai", "juin", "juillet", "aout", "septembre", "octobre", "novembre", "decembre" };
            int ind, nbMois = 0, anneAnterieur = 0, anneeEnCours, nbtotEntrees = 0;
            float[] lesMontantRecettes;
            float min, moyenne = 0, valeurUtilisateur, max = 0, recette = 0;
            bool n;
            string moisSupp="", valeurSaisie;

            #region demande du mois
            //on demande de saisir le nombres de mois pour pouvoir creer le tableau plus tard  
            do
            {
                Console.WriteLine("veuillez indiquer le nombre de mois");
                valeurSaisie = Console.ReadLine();
                int.TryParse(valeurSaisie, out nbMois);
                if (nbMois < 1 || nbMois > 12)
                {
                    Console.WriteLine("Erreur de saisie : le nombre de mois doit entre 1 et 12 ");

                }
            } while (nbMois < 1 || nbMois > 12);
            #endregion

            #region demande val utilisateur
            //on fait un controle de saisie pour avoir que des chiffres
            do
            {
                //on demande de saisir la valeur pour laquelle on va montrer les recette superieur a cela
                Console.WriteLine("indiquer la valeur ou vous voulez voir les recettes superieur ");
                valeurSaisie = Console.ReadLine();
                n = float.TryParse(valeurSaisie, out valeurUtilisateur);
                if (n == false)
                {
                    Console.WriteLine("veuillez saisir un nombre et non des caractères\n");
                }
            } while (n == false); 
            #endregion

            lesMontantRecettes = new float [nbMois];

            #region boucle, tab, moyenne,val,max
            //on boucle sur le nombre de mois et on fait une fonction max une fonction moyenne et on teste pour afficher les recettes superieur a la valeur saisie  
            for (ind = 0; ind < nbMois; ind++)
            {
                Console.WriteLine("saisissez la recette pour le mois :  " + lesMois[ind]);
                valeurSaisie = Console.ReadLine();
                float.TryParse(valeurSaisie, out lesMontantRecettes[ind]);
                recette += lesMontantRecettes[ind];

                if (max < lesMontantRecettes[ind])
                {
                    max = lesMontantRecettes[ind];
                }

                moyenne += lesMontantRecettes[ind];

                if (valeurUtilisateur < lesMontantRecettes[ind])
                {
                    moisSupp += " \n\t- " + lesMois[ind] + " " + "dont la recette est : " + lesMontantRecettes[ind] + "\n\t";
                }
            }
            #endregion

            #region min
            // on defini min ici car dans la boucle for d'avant l'indice de lesMontantRecette reste a 0 et ne change pas car elle est en dehors de la boucle, ca ne marche pas parce que le tableau n est âs encore declarée
            min = lesMontantRecettes[0];

            for (ind = 0; ind < lesMontantRecettes.Length; ind++)
            {

                if (min > lesMontantRecettes[ind])
                {
                    min = lesMontantRecettes[ind];
                }
            } 
            #endregion
            Console.Clear ();

            #region affichage annee + tab nbMois

            //on cree le tableau de la longeur du nombre de mois que l on veut entrer 
            lesEntrees = new int[nbMois];
            anneeEnCours = DateTime.Now.Year;
            anneAnterieur = anneeEnCours - 1;
            Console.WriteLine("vous allez saisir le nombre d'entres realises sur l'annees " + anneAnterieur); 
            #endregion

            #region nbEntrees
            //on boucle sur la longeur du tableau pour pouvoir demander les entrées on ajoute le nombre total d entrer dans la meme boucle 
            for (ind = 0; ind < lesEntrees.Length; ind++)
            {
                Console.WriteLine("saisissez le nombre d'entrees pour " + lesMois[ind] + " : ");
                valeurSaisie = Console.ReadLine();
                int.TryParse(valeurSaisie, out lesEntrees[ind]);
                nbtotEntrees += lesEntrees[ind];
            } 
            #endregion

            Console.Clear();

            #region affichages de fin
            //afficher le nombre d'entrer
            Console.WriteLine("\n Montant total d'entrees pour l'annes " + anneAnterieur + " : " + nbtotEntrees);

            //affiche la recette totale
            Console.WriteLine("\n la recette total sur la periode de " + nbMois + " demandé est de " + recette + " euros.");

            //affiche la recette minimun et maximum
            Console.WriteLine("\n la recette minimum est de  " + min + " euros. et le maximum est de " + max + ".");

            //affiche la moyenne
            Console.WriteLine("\n la recette moyenne est de " + moyenne / nbMois + " euros" + " sur une periode de " + nbMois + " mois.\n\n ");

            //affiche la recette superieur
            Console.WriteLine("\n les mois ou la recette est superieur a  " + valeurUtilisateur + " sont : \n\t" + moisSupp);

            Console.ReadLine();
            //finir le programme
            Console.Clear();
            Console.WriteLine("\n appuyer sur entree pour arreter le programme"); 
            #endregion

        }
    }
}

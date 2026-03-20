using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pokemon_agenda
{
    internal class Pokemon
    {

        string Nome;
        string Tipo;
        int Nivel;
        int Vida;
        int Dano;

        public Pokemon(string nomePokemon, string tipoPokemon, int nivelPokemon)
        {
            Nome = nomePokemon;
            Tipo = tipoPokemon;
            Nivel = nivelPokemon;
            Vida = 100;
            Dano = 20;
        }

        public void fnDescricao()
        {
            MessageBox.Show($"Pokemon: {Nome}, Tipo: {Tipo}, " +
                $"Nível: {Nivel}, Vida: {Vida}, Dano {Dano}");
        }
    }
}

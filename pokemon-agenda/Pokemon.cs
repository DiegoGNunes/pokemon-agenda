using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pokemon_agenda
{
    public class Pokemon
    {

       public string Nome {  get; set; }
       public string Tipo { get; set; }
       public int Nivel {  get; set; }
       public int Vida { get; set; }
       public int Dano { get; set; }

        /// <summary>
        /// Inicializa a minha classe de registro de Pokémon
        /// (<paramref name="nomePokemon"/>, <paramref name="tipoPokemon"/>, <paramref name="nivelPokemon"/>)
        ///
        /// <list type="bullet">
        /// <item>nomePokemon: Essa variável vai salvar o nome do meu Pokémon</item>
        /// <item>tipoPokemon: Essa variável vai salvar o tipo do meu Pokémon</item>
        /// <item>nivelPokemon: Essa variável vai salvar nível inicial do meu Pokémon</item>
        /// </list>
        /// </summary>
        /// 
        /// <param name="nomePokemon">Vai ser o nome dado ao meu Pokémon</param>
        /// <param name="tipoPokemon">Vai ser o tipo do Pokémon</param>
        /// <param name="nivelPokemon">Vai ser o nível inicial do Pokémon</param>
        public Pokemon(string nomePokemon, string tipoPokemon, int nivelPokemon)
        {
            Nome = nomePokemon;
            Tipo = tipoPokemon;
            Nivel = nivelPokemon;
            Vida = nivelPokemon * 50;
            Dano = nivelPokemon * 15;
        }
        /// <summary>
        /// Essa função vai mostrar a descrição do Pokémon que foi salvo.
        /// </summary>
        public void fnDescricao()
        {
            MessageBox.Show($"Pokemon: {Nome}, Tipo: {Tipo}, " +
                $"Nível: {Nivel}, Vida: {Vida}, Dano {Dano}");
        }

        public string fnLinkImg()
        {
            string nomeTratado = Nome.Replace(" ", "-").Replace(".", "");

            return $"https://img.pokemondb.net/artwork/{nomeTratado}.jpg";
        }

        public void fnTreinar() 
        {
            Nivel++;

            Vida = Nivel * 70;
            Dano = Nivel * 15;
        }
    }

}

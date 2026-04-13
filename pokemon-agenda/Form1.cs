using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pokemon_agenda
{
    public partial class FmCadastroPokemon : Form
    {
        BindingList<Pokemon> listaPokemon = new BindingList<Pokemon>();
        public FmCadastroPokemon()
        {
            InitializeComponent();
            // DataGridView Visualizador organizado de dados

            Pokemon p1 = new Pokemon("Pikachu", "Elétrico", 5);
            Pokemon p2 = new Pokemon("Charmander", "Fogo", 99);
            Pokemon p3 = new Pokemon("Bulbasaur", "Grama", 15);
            Pokemon p4 = new Pokemon("Squirtle", "Água", 29);

            listaPokemon.Add(p1);
            listaPokemon.Add(p2);
            listaPokemon.Add(p3);
            listaPokemon.Add(p4);

            dgvListaPokemon.DataSource = listaPokemon;


        }

        
        private void fnLimpar()
        {
            txtNome.Clear();
            cbTipo.SelectedIndex = -1;
            numNivel.Value = 1;

            txtNome.Focus();

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string nomePokemon = txtNome.Text;
            string tipoPokemon = cbTipo.Text;
            int nivelPokemon = (int)numNivel.Value;

            Pokemon poke = new Pokemon(nomePokemon, tipoPokemon, nivelPokemon);

            poke.fnDescricao();
            listaPokemon.Add(poke);


            fnLimpar();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            fnLimpar();

        }

        private void FmCadastroPokemon_Load(object sender, EventArgs e)
        {
            
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            if (dgvListaPokemon.CurrentRow != null)
            {
                //pegar a linha selecionada!
                //                                            (ConverteParaOTipo)pegar linha selecionada do DGV
                Pokemon PokemonSelecionado = (Pokemon)dgvListaPokemon.CurrentRow.DataBoundItem;
                //char = "a"
                //string = "texto diverso"
                //int = 57
                //double = 32.65
                //var


                //PokemonSelecionado.fnDescricao();

                FormDetalhesPokemon formD = new FormDetalhesPokemon();
                formD.pokemonRecebido = PokemonSelecionado;

                // ShowDialog() "forço" o usuário a focar na nova tela
                // Show() usuário pode usar qualquer tela simultaneamente
                formD.ShowDialog();

            }else
            {
                MessageBox.Show("Selecione um dos Pokemon na lista");
            }
            
        }

        private void btnTreinar_Click(object sender, EventArgs e)
        {
            if (dgvListaPokemon.CurrentRow != null)
            {
                Pokemon pokemonParaTreinar = (Pokemon)dgvListaPokemon.CurrentRow.DataBoundItem;

                pokemonParaTreinar.fnTreinar();

                dgvListaPokemon.Refresh();

                MessageBox.Show($"o Pokemon {pokemonParaTreinar.Nome} subiu 1 nível", "Alerta de Treinamento");
            }
        }
    }
}

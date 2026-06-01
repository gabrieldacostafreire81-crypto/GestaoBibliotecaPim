using System;
using System.Collections.Generic;

namespace SistemaBiblioteca
{
    // ==========================================
    // CAMADA: MODEL (Estrutura de Dados)
    // ==========================================

    // Classe base abstrata para todos os itens do acervo
    public abstract class ItemAcervo 
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public DateTime DataDevolucaoPrevista { get; set; }

        public ItemAcervo(int id, string titulo, DateTime dataDevolucao) 
        {
            Id = id;
            Titulo = titulo;
            DataDevolucaoPrevista = dataDevolucao;
        }

        // Método abstrato para exibição de detalhes (Polimorfismo)
        public abstract void ExibirDetalhes();
    }

    // Especialização da classe base para representar um Livro
    public class Livro : ItemAcervo 
    {
        public string Autor { get; set; }

        public Livro(int id, string titulo, string autor, DateTime devolucao) 
            : base(id, titulo, devolucao) 
        {
            Autor = autor;
        }

        // Sobrescreve o método base para exibir os dados específicos do livro
        public override void ExibirDetalhes() 
        {
            Console.WriteLine($"[LIVRO] ID: {Id} | Título: {Titulo} | Autor: {Autor}");
        }
    }


    // ==========================================
    // CAMADA: CONTROLLER (Lógica de Negócio)
    // ==========================================

    public class AcervoController 
    {
        private List<ItemAcervo> _itens = new List<ItemAcervo>();

        // Adiciona um novo item (livro/revista) ao acervo
        public void RegistrarItem(ItemAcervo item) 
        {
            _itens.Add(item);
        }

        // Retorna a lista completa de itens cadastrados
        public List<ItemAcervo> ObterTodosOsItens() 
        {
            return _itens;
        }

        // Regra de Negócio: Calcula multa de R$ 2,00 por dia de atraso
        public double CalcularMulta(ItemAcervo item) 
        {
            if (DateTime.Now > item.DataDevolucaoPrevista) 
            {
                int diasDeAtraso = (DateTime.Now - item.DataDevolucaoPrevista).Days;
                return diasDeAtraso * 2.00;
            }
            return 0;
        }
    }


    // ==========================================
    // CAMADA: VIEW (Interface do Usuário)
    // ==========================================

    class Program 
    {
        static void Main() 
        {
            AcervoController controller = new AcervoController();

            // Instanciando um livro com data de devolução atrasada para teste do sistema
            var novoLivro = new Livro(1, "Estruturas de Dados", "Andrew Tanenbaum", DateTime.Now.AddDays(-3));
            controller.RegistrarItem(novoLivro);

            Console.WriteLine("--- GESTÃO DE BIBLIOTECA - PIM III ---");
            
            // Percorre o acervo exibindo os detalhes e aplicando as regras de negócio
            foreach (var item in controller.ObterTodosOsItens()) 
            {
                item.ExibirDetalhes();
                double multa = controller.CalcularMulta(item);
                
                if (multa > 0) 
                {
                    Console.WriteLine($"STATUS: Em atraso. Multa acumulada: R$ {multa:F2}");
                } 
                else 
                {
                    Console.WriteLine("STATUS: Devolução em dia.");
                }
            }

            Console.ReadLine();
        }
    }
}

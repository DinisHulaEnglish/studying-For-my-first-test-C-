using System;

namespace ConsoleApp4;
{
public class Produto
    {

    public string nome;

    public double preço;
    
    //Construtor
    public Produto(string nome, double preço)
    {
        this.nome = nome;
        this.preço = preço;


    }
´//Método
    public void ExibirProduto()
    {

        Console.WriteLine("O produto" + nome + "custa" + preco + "euros.");

    }

    static void Main(String[] args)
    {
        Console.WriteLine("Escreve o nome do produto");
        string nome = Console.ReadLine();

        Console.WriteLine("Escreve o Preço do produto");
        double preço = Convert.ToDouble(Console.ReadLine());



        Produto prod = new Produto( nome,  preço);
        prod.ExibirProduto();


    }

       




}










}

using System;
namespace Todolist; 
public class Todo
{
  public string tarefa { get; set; }
  public bool concluida { get; set; }
  public DateTime dataCriacao { get; set; }

  public Todo(string tarefa)
  {
    this.tarefa = tarefa;
    this.concluida = false;
    this.dataCriacao = DateTime.Now;
  }


  public class Program
  {
    public static void Main()
    {
      Console.WriteLine("Bem-vindo à sua lista de tarefas!");
      Console.WriteLine("Digite a tarefa que deseja adicionar:");
      string tarefa = Console.ReadLine();
      Todo novaTarefa = new Todo(tarefa);
      Console.WriteLine($"Tarefa '{novaTarefa.tarefa}' adicionada com sucesso!");

      Console.WriteLine("Deseja marcar a tarefa como concluída? (s/n)");
      string resposta = Console.ReadLine(); 
      Console.WriteLine("---------------------") ;;
      if (resposta.ToLower() == "s")
      {
        novaTarefa.concluida = true;
        Console.WriteLine($"Tarefa '{novaTarefa.tarefa}' marcada como concluída!");
      }
      else
      {
        Console.WriteLine($"Tarefa '{novaTarefa.tarefa}' permanece pendente.");
    }
    Console.WriteLine("Deseja visualizar a tarefa? (s/n)");
    resposta = Console.ReadLine();
    Console.WriteLine("---------------------") ;
    if (resposta.ToLower() == "s")
    {
      Console.WriteLine($"Tarefa: {novaTarefa.tarefa}");
      Console.WriteLine($"Concluída: {(novaTarefa.concluida ? "Sim" : "Não")}");
      Console.WriteLine($"Data de Criação: {novaTarefa.dataCriacao}");
    }
    else
    {
      Console.WriteLine("Encerrando o programa. Tenha um ótimo dia!");
    }





    
  }
}

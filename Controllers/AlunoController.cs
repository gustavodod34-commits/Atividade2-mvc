using Microsoft.AspNetCore.Mvc;
using MeuProjeto.Models; // Use o mesmo nome do namespace do passo anterior

namespace MeuProjeto.Controllers;

public class AlunosController : Controller
{
    // Criando uma lista simulada de alunos
    private static List<Aluno> listaAlunos = new List<Aluno>
    {
        new Aluno { Id = 1, Nome = "Ana Silva", Matricula = "2026001", Curso = "Análise e Desenvolvimento de Sistemas" },
        new Aluno { Id = 2, Nome = "Bruno Costa", Matricula = "2026002", Curso = "Sistemas de Informação" },
        new Aluno { Id = 3, Nome = "Carla Souza", Matricula = "2026003", Curso = "Ciência da Computação" }
    };

    // Ação que vai abrir a página de listagem
    public IActionResult Index()
    {
        return View(listaAlunos);
    }
}
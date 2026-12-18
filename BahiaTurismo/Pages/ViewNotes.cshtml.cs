using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly string _filesDirectory;

        public ViewNotesModel(IWebHostEnvironment environment)
        {
            _filesDirectory = Path.Combine(environment.WebRootPath, "files");
            Directory.CreateDirectory(_filesDirectory);
        }

        [BindProperty]
        [Required(ErrorMessage = "Informe o título da anotação.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Informe o conteúdo da anotação.")]
        public string Conteudo { get; set; } = string.Empty;

        public List<string> Arquivos { get; set; } = new List<string>();
        public string? ArquivoSelecionado { get; set; }
        public string? ConteudoSelecionado { get; set; }
        public string? MensagemSucesso { get; set; }

        public void OnGet(string? arquivo)
        {
            CarregarArquivos();

            if (!string.IsNullOrWhiteSpace(arquivo))
            {
                string nomeSeguro = Path.GetFileName(arquivo);
                string caminhoCompleto = Path.Combine(_filesDirectory, nomeSeguro);

                if (nomeSeguro.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(caminhoCompleto))
                {
                    ArquivoSelecionado = nomeSeguro;
                    ConteudoSelecionado = System.IO.File.ReadAllText(caminhoCompleto);
                }
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CarregarArquivos();
                return Page();
            }

            string nomeLimpo = LimparNomeArquivo(Titulo);
            string nomeArquivo = $"{nomeLimpo}.txt";
            string caminhoCompleto = Path.Combine(_filesDirectory, nomeArquivo);

            System.IO.File.WriteAllText(caminhoCompleto, Conteudo);

            MensagemSucesso = $"Anotação salva como '{nomeArquivo}'.";
            ModelState.Clear();
            Titulo = string.Empty;
            Conteudo = string.Empty;

            CarregarArquivos();
            ArquivoSelecionado = nomeArquivo;
            ConteudoSelecionado = System.IO.File.ReadAllText(caminhoCompleto);

            return Page();
        }

        private void CarregarArquivos()
        {
            Arquivos = Directory.GetFiles(_filesDirectory, "*.txt")
                .Select(Path.GetFileName)
                .Where(nome => !string.IsNullOrEmpty(nome))
                .Select(nome => nome!)
                .OrderBy(nome => nome)
                .ToList();
        }

        private static string LimparNomeArquivo(string nome)
        {
            char[] invalidos = Path.GetInvalidFileNameChars();
            string limpo = new string(nome.Trim().Where(c => !invalidos.Contains(c)).ToArray());
            limpo = limpo.Replace(" ", "_");
            return string.IsNullOrWhiteSpace(limpo) ? $"nota_{DateTime.Now:yyyyMMddHHmmss}" : limpo;
        }
    }
}
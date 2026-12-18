using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BahiaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class RegistroLogsModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Informe a descrição da operação.")]
        public string Operacao { get; set; } = "Criação de reserva - Pacote Salvador";

        public string? MensagemStatus { get; set; }
        public List<string> LogsEmMemoria { get; set; } = new List<string>();

        public void OnGet()
        {
            LogsEmMemoria = LogService.MemoryLogs;
        }

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                LogsEmMemoria = LogService.MemoryLogs;
                return;
            }

            Action<string> registrarLog = LogService.CreateMulticastLogger();
            registrarLog(Operacao);

            MensagemStatus = "Operação registrada no Console, no arquivo logs.txt e na memória.";
            LogsEmMemoria = LogService.MemoryLogs;
        }
    }
}
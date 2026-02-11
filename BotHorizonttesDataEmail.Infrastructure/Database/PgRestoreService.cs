using BotHorizonttesDataEmail.Application.Interfaces;
using BotHorizonttesDataEmail.Domain.Settings;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;

namespace BotHorizonttesDataEmail.Infrastructure.Database
{
    public class PgRestoreService : IDataBaseRestore
    {
        private readonly PostgresSettings _postgresSettings;
        private readonly PathSettings _pathSettings;

        public PgRestoreService(PostgresSettings postgresSettings, PathSettings pathSettings)
        {
            _postgresSettings = postgresSettings;
            _pathSettings = pathSettings;
        }

        public async Task RestoreAsync ()
        {
            Console.WriteLine("Iniciando restauração do banco de dados...");
            var backupFile = Path.Combine(_pathSettings.DataFile, "sienge_lafe.dmpc");
            if (!File.Exists(backupFile))
            {
                throw new FileNotFoundException($"Arquivo de dados não encontrado: {backupFile}");
 
            }
            var psi = new ProcessStartInfo
            {
                FileName = _postgresSettings.PgRestorePath,
                Arguments = 
                $"-h {_postgresSettings.Host} " +
                $"-p {_postgresSettings.Port}" +
                $" -U {_postgresSettings.Username}" +
                $" -d {_postgresSettings.Database} " +
                $"-v \"{backupFile}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                Environment =
                {
                    ["PGPASSWORD"] = _postgresSettings.Password
                }
            };
            using var process = new Process { StartInfo = psi };
            process.Start();
            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            if (process.ExitCode == 0)
            {
                Console.WriteLine("Restauração concluída com sucesso.");
                Console.WriteLine(output);
            }
            else
            {
                Console.WriteLine($"Erro na restauração do banco de dados. Código de saída: {process.ExitCode}");
                Console.WriteLine(error);
            }
        }
    }
}

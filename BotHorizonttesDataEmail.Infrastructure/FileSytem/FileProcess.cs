using BotHorizonttesDataEmail.Application.Interfaces;
using BotHorizonttesDataEmail.Domain.Settings;
using ICSharpCode.SharpZipLib.GZip;
using OpenQA.Selenium.DevTools.V142.Network;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

namespace BotHorizonttesDataEmail.Infrastructure.FileSytem
{
    public class FileProcess : IFileProcess
    {
        private readonly PathSettings _pathSettings;

        public FileProcess(PathSettings pathSettings)
        {
            _pathSettings = pathSettings;
        }

        public async Task ProcessAsync()
        {
            Console.WriteLine("iniciando Processamento de arquivos...");

            Directory.CreateDirectory(_pathSettings.DataFile);

            var finalFileGzip = Path.Combine(_pathSettings.Download, "sienge_lafe.dmpc.gz");
            if (File.Exists(finalFileGzip))
            {
                File.Delete(finalFileGzip);
                Console.WriteLine("Arquivo .gz antigo encontrado e deletado.");
            }

            var lastFile = Directory.GetFiles(_pathSettings.Download, "sie*.gz").Select(f => new FileInfo(f)).OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
            if (lastFile == null)
            {

                Console.WriteLine("Nenhum arquivo sie*.gz encontrado.");

            }

            lastFile.MoveTo(finalFileGzip);
            Console.WriteLine($"Arquivo renomeado para {Path.GetFileName(finalFileGzip)}");
            var extractedfile = Path.Combine(_pathSettings.DataFile, "sienge_lafe.dmpc");
            if (File.Exists(extractedfile))
            {
                File.Delete(extractedfile);
                Console.WriteLine("Arquivo extraído antigo encontrado e deletado.");
            }

            using var entry = File.OpenRead(finalFileGzip);
            using var gzip = new GZipStream(entry, CompressionMode.Decompress);
            using var output = File.Create(extractedfile);
            gzip.CopyTo(output);
            Console.WriteLine($"Arquivo extraído para {extractedfile} com sucesso ");
        
        }
    }
}

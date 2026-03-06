using BotHorizonttesDataEmail.Application.Interfaces;

namespace BotHorizonttesDataEmail.Application.Services
{
    public class BotOrchestrator : IBotOrchestrator
    {
        private readonly IBotAutomation _automation;
        private readonly IFileProcess _process;
        private readonly IDataBaseRestore _dataBaseRestore;

        public BotOrchestrator(IBotAutomation automation, IFileProcess process, IDataBaseRestore dataBaseRestore)
        {
            _automation = automation;
            _process = process;
            _dataBaseRestore = dataBaseRestore;
        }

        public async Task ExcuteAsync()
        {
            try
            {
                 await _automation.ExecuteAsync();
                await _process.ProcessAsync();
                await _dataBaseRestore.RestoreAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}

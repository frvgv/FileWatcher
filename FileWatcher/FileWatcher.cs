namespace FileWatcher;

public class CustomFileWatcher
{
    FileSystemWatcher _watcher;
    Dictionary<string, DateTime> _ultimoProcessamento;
    TimeSpan _intervaloProcessamento = TimeSpan.FromMilliseconds(500);

    public CustomFileWatcher(string caminhoArquivo)
    {
        _ultimoProcessamento = new Dictionary<string, DateTime>();
        _watcher = new FileSystemWatcher();
        _watcher.Path = caminhoArquivo;
        _watcher.Filter = "*.*";
        _watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
        _watcher.Created += OnCreated;
        _watcher.Changed += OnChanged;
        _watcher.Deleted += OnDeleted;
        _watcher.Renamed += OnRenamed;
    }

    private void OnRenamed(object sender, RenamedEventArgs e)
    {
        if (IsArquivoTemporario(e.Name))
        {
            return;
        }

        Console.WriteLine($"Arquivo Renomeado:");
        Console.WriteLine($"  De: {e.OldName}");
        Console.WriteLine($"  Para: {e.Name}");
        Console.WriteLine($"Caminho Completo: {e.FullPath}");
        Console.WriteLine($"Tipo de Mudança: {e.ChangeType}");
    }

    private void OnDeleted(object sender, FileSystemEventArgs e)
    {
        if(IsArquivoTemporario(e.Name))
        {
            return;
        }

        Console.WriteLine($"Arquivo Deletado: {e.Name}");
        Console.WriteLine($"Caminho Completo: {e.FullPath}");
        Console.WriteLine($"Tipo de Mudança: {e.ChangeType}");
    }

    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        if(IsArquivoTemporario(e.Name))
        {
            return;
        }

        if(DeveProcessar(e.FullPath))
        {
            Console.WriteLine($"Arquivo Modificado: {e.Name}");
            Console.WriteLine($"Caminho Completo: {e.FullPath}");
            Console.WriteLine($"Tipo de Mudança: {e.ChangeType}");
        }
    }

    private void OnCreated(object sender, FileSystemEventArgs e)
    {
        if(IsArquivoTemporario(e.Name))
        {
            return;
        }

        Console.WriteLine($"Arquivo Criado: {e.Name}");
        Console.WriteLine($"Caminho Completo: {e.FullPath}");
        Console.WriteLine($"Tipo de Mudança: {e.ChangeType}");
    }

    public void Iniciar()
    {
        _watcher.EnableRaisingEvents = true;
        Console.WriteLine("Monitorando... Pressione Enter para sair.");
    }

    public void Parar()
    {
        _watcher.EnableRaisingEvents = false;
    }

    // Debouncing
    public bool DeveProcessar(string caminhoArquivo)
    {
        if (!_ultimoProcessamento.ContainsKey(caminhoArquivo))
        {
            _ultimoProcessamento[caminhoArquivo] = DateTime.Now;
            return true;
        }

        DateTime now = DateTime.Now;
        DateTime ultimaAtualizacao = _ultimoProcessamento[caminhoArquivo];
        TimeSpan diferenca = now - ultimaAtualizacao;

        if(diferenca.TotalMilliseconds > _intervaloProcessamento.TotalMilliseconds)
        {
            _ultimoProcessamento[caminhoArquivo] = now;
            return true;
        }
        else
        {
            return false;
        }
    }

    // Ignorar arquivos temporários
    private bool IsArquivoTemporario(string nomeArquivo)
    {
        if(nomeArquivo.StartsWith("."))
        {
            return true;
        }

        string[] extensoesTemporarias = { ".swp", ".tmp", ".temp", ".kate-swp", ".part" };

        foreach(var ext in extensoesTemporarias)
        {
            if(nomeArquivo.EndsWith(ext))
            {
                return true;
            }
        }

        return false;
    }
}

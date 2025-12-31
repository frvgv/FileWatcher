

using FileWatcher;

var watcher = new CustomFileWatcher(@"/home/frvgv/Documentos/Coding/CodeCrafters/FileWatcher/monitored_folder/");

watcher.Iniciar();

Console.ReadLine();

watcher.Parar();
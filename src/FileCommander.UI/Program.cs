using FileCommander.Application.Abstractions;
using FileCommander.Application.Panels;
using FileCommander.Infrastructure;
using FileCommander.UI.App;
using FileCommander.UI.Terminal;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddInfrastructure();

using var provider = services.BuildServiceProvider();
var fileSystem = provider.GetRequiredService<IFileSystemService>();

var startPath = Environment.CurrentDirectory;
var left = new PanelState(fileSystem);
var right = new PanelState(fileSystem);
await left.LoadAsync(startPath);
await right.LoadAsync(startPath);

using var terminal = TerminalSession.Start();
await new FileCommanderApp(left, right).RunAsync();

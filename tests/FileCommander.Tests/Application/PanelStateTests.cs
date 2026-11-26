using FileCommander.Application.Panels;

namespace FileCommander.Tests.Application;

public sealed class PanelStateTests
{
    private const string Work = "/work";

    private static FakeFileSystemService GridFileSystem(int fileCount)
    {
        var files = Enumerable.Range(0, fileCount)
            .Select(i => FakeFileSystemService.File(Work, $"f{i:D2}.txt"))
            .ToArray();
        return new FakeFileSystemService().WithDirectory(Work, files);
    }

    private static async Task<PanelState> LoadGridAsync(int fileCount, int rows = 3, int visibleColumns = 2)
    {
        var panel = new PanelState(GridFileSystem(fileCount));
        await panel.LoadAsync(Work);
        panel.SetViewport(rows, visibleColumns);
        return panel;
    }

    [Fact]
    public async Task LoadAsync_PinsParentLinkFirstAndSortsDirectoriesBeforeFiles()
    {
        var fileSystem = new FakeFileSystemService().WithDirectory(Work,
            FakeFileSystemService.File(Work, "zeta.txt"),
            FakeFileSystemService.Dir(Work, "beta"),
            FakeFileSystemService.File(Work, "alpha.txt"),
            FakeFileSystemService.Dir(Work, "Alpha"));
        var panel = new PanelState(fileSystem);

        await panel.LoadAsync(Work);

        Assert.Equal(new[] { "..", "Alpha", "beta", "alpha.txt", "zeta.txt" }, panel.Items.Select(i => i.Name));
        Assert.True(panel.Items[0].IsParentLink);
        Assert.Equal("/", panel.Items[0].FullPath);
    }

    [Fact]
    public async Task LoadAsync_RootHasNoParentLink()
    {
        var panel = new PanelState(new FakeFileSystemService()
            .WithDirectory("/", FakeFileSystemService.Dir("/", "home")));

        await panel.LoadAsync("/");

        Assert.Equal(new[] { "home" }, panel.Items.Select(i => i.Name));
    }

    [Fact]
    public async Task MoveDownAndUp_StayWithinBounds()
    {
        var panel = await LoadGridAsync(fileCount: 2);

        panel.MoveUp();
        Assert.Equal(0, panel.CursorIndex);

        panel.MoveDown();
        panel.MoveDown();
        panel.MoveDown();
        Assert.Equal(2, panel.CursorIndex);
    }

    [Fact]
    public async Task MoveDown_FollowsColumnMajorOrderAcrossColumns()
    {
        var panel = await LoadGridAsync(fileCount: 7);

        panel.MoveDown();
        panel.MoveDown();
        panel.MoveDown();

        Assert.Equal(3, panel.CursorIndex);
    }

    [Fact]
    public async Task MoveRight_KeepsRowAndStopsAtPanelEnd()
    {
        var panel = await LoadGridAsync(fileCount: 7);

        panel.MoveRight();
        Assert.Equal(3, panel.CursorIndex);

        panel.MoveRight();
        Assert.Equal(6, panel.CursorIndex);

        panel.MoveRight();
        Assert.Equal(6, panel.CursorIndex);
    }

    [Fact]
    public async Task MoveLeft_KeepsRowAndStopsAtFirstColumn()
    {
        var panel = await LoadGridAsync(fileCount: 7);
        panel.MoveDown();
        panel.MoveRight();

        panel.MoveLeft();
        Assert.Equal(1, panel.CursorIndex);

        panel.MoveLeft();
        Assert.Equal(1, panel.CursorIndex);
    }

    [Fact]
    public async Task PageDownAndUp_MoveByScreenfulAndClamp()
    {
        var panel = await LoadGridAsync(fileCount: 7);

        panel.PageDown();
        Assert.Equal(6, panel.CursorIndex);

        panel.PageDown();
        Assert.Equal(7, panel.CursorIndex);

        panel.PageUp();
        Assert.Equal(1, panel.CursorIndex);
    }

    [Fact]
    public async Task MoveToLast_ScrollsViewportToShowCursorColumn()
    {
        var panel = await LoadGridAsync(fileCount: 7, rows: 3, visibleColumns: 2);

        panel.MoveToLast();
        Assert.Equal(1, panel.ViewportLeftColumn);

        panel.MoveToFirst();
        Assert.Equal(0, panel.ViewportLeftColumn);
    }

    [Fact]
    public async Task EnterSelectedAsync_OnFile_DoesNothing()
    {
        var panel = await LoadGridAsync(fileCount: 2);
        panel.MoveDown();

        await panel.EnterSelectedAsync();

        Assert.Equal(Work, panel.Location);
        Assert.Equal("f00.txt", panel.CurrentItem!.Name);
    }

    [Fact]
    public async Task EnterSelectedAsync_OnDirectory_OpensIt()
    {
        var fileSystem = new FakeFileSystemService()
            .WithDirectory(Work, FakeFileSystemService.Dir(Work, "sub"))
            .WithDirectory("/work/sub", FakeFileSystemService.File("/work/sub", "x.txt"));
        var panel = new PanelState(fileSystem);
        await panel.LoadAsync(Work);
        panel.MoveDown();

        await panel.EnterSelectedAsync();

        Assert.Equal("/work/sub", panel.Location);
        Assert.Equal(new[] { "..", "x.txt" }, panel.Items.Select(i => i.Name));
    }

    [Fact]
    public async Task GoUpAsync_RestoresCursorOnFolderWeLeft()
    {
        var fileSystem = new FakeFileSystemService()
            .WithDirectory(Work,
                FakeFileSystemService.Dir(Work, "a"),
                FakeFileSystemService.Dir(Work, "b"),
                FakeFileSystemService.Dir(Work, "c"))
            .WithDirectory("/work/c", FakeFileSystemService.File("/work/c", "x.txt"));
        var panel = new PanelState(fileSystem);
        await panel.LoadAsync(Work);
        panel.MoveDown();
        panel.MoveDown();
        panel.MoveDown();
        await panel.EnterSelectedAsync();

        await panel.GoUpAsync();

        Assert.Equal(Work, panel.Location);
        Assert.Equal("c", panel.CurrentItem!.Name);
    }

    [Fact]
    public async Task EnterSelectedAsync_OnParentLink_GoesUp()
    {
        var fileSystem = new FakeFileSystemService()
            .WithDirectory("/", FakeFileSystemService.Dir("/", "work"))
            .WithDirectory(Work, FakeFileSystemService.File(Work, "x.txt"));
        var panel = new PanelState(fileSystem);
        await panel.LoadAsync(Work);

        await panel.EnterSelectedAsync();

        Assert.Equal("/", panel.Location);
        Assert.Equal("work", panel.CurrentItem!.Name);
    }

    [Fact]
    public async Task GoUpAsync_AtRoot_DoesNothing()
    {
        var panel = new PanelState(new FakeFileSystemService()
            .WithDirectory("/", FakeFileSystemService.File("/", "x.txt")));
        await panel.LoadAsync("/");

        await panel.GoUpAsync();

        Assert.Equal("/", panel.Location);
    }

    [Fact]
    public async Task LoadAsync_PermissionDenied_KeepsLocationAndReportsStatus()
    {
        var fileSystem = new FakeFileSystemService()
            .WithDirectory(Work, FakeFileSystemService.Dir(Work, "locked"))
            .WithFailure("/work/locked", new UnauthorizedAccessException());
        var panel = new PanelState(fileSystem);
        await panel.LoadAsync(Work);
        panel.MoveDown();

        await panel.EnterSelectedAsync();

        Assert.Equal(Work, panel.Location);
        Assert.Equal("Permission denied: /work/locked", panel.StatusMessage);
        Assert.Equal("locked", panel.CurrentItem!.Name);
    }

    [Fact]
    public async Task LoadAsync_IoFailure_ReportsStatusWithoutThrowing()
    {
        var panel = new PanelState(new FakeFileSystemService()
            .WithFailure(Work, new IOException("Read-only file system")));

        await panel.LoadAsync(Work);

        Assert.Equal(string.Empty, panel.Location);
        Assert.Equal("Cannot read /work: Read-only file system", panel.StatusMessage);
    }
}

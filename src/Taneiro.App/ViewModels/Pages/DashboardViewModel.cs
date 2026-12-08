using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Taneiro.Application.UseCases.StudySets;

namespace Taneiro.App.ViewModels.Pages;

public sealed partial class DashboardViewModel : BaseViewModel
{
    private readonly GetStudySetsUseCase _getStudySetsUseCase;
    private readonly ILogger<DashboardViewModel> _logger;
    private CancellationTokenSource? _loadCts;

    [ObservableProperty]
    private string _studySetCountText = "登録済み学習セット：読み込み中...";

    public DashboardViewModel(
        GetStudySetsUseCase getStudySetsUseCase,
        ILogger<DashboardViewModel> logger)
    {
        _getStudySetsUseCase = getStudySetsUseCase ?? throw new ArgumentNullException(nameof(getStudySetsUseCase));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public override string PageTitle => "ホーム";

    public override void OnNavigatedTo()
    {
        _ = LoadSummaryAsync();
    }

    public override void OnNavigatedFrom()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = null;
    }

    private async Task LoadSummaryAsync()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        var cancellationToken = _loadCts.Token;

        try
        {
            var studySets = await _getStudySetsUseCase.ExecuteAsync(cancellationToken);
            StudySetCountText = $"登録済み学習セット：{studySets.Count}件";
        }
        catch (OperationCanceledException)
        {
            // 画面離脱によるキャンセルはエラー扱いしない
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ホーム画面の学習セット件数取得に失敗しました。");
            StudySetCountText = "登録済み学習セット：取得できませんでした";
        }
    }
}

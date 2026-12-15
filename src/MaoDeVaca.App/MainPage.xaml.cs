using System.Collections.Specialized;
using System.ComponentModel;
using MaoDeVaca.App.Drawables;
using MaoDeVaca.App.Themes;
using MaoDeVaca.App.Views;
using MaoDeVaca.Presentation.ViewModels;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace MaoDeVaca.App;

public partial class MainPage : ContentPage
{
    private readonly ComparatorViewModel _viewModel;
    private readonly WatermarkDrawable _watermarkDrawable = new();
    private readonly Dictionary<int, ProductCardView> _cardViews = [];
    private CancellationTokenSource? _wheelCts;
    private CancellationTokenSource? _celebrateCts;

    public MainPage(ComparatorViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _viewModel = viewModel;
        InitializeComponent();
        BindingContext = _viewModel;

        WatermarkView.Drawable = _watermarkDrawable;
        SyncThemeVisuals();
        SyncCarouselCards();

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        _viewModel.CarouselChanged += OnCarouselChanged;
        _viewModel.Cards.CollectionChanged += OnCardsCollectionChanged;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ComparatorViewModel.ThemeMode):
                SyncThemeVisuals();
                break;

            case nameof(ComparatorViewModel.IsCalculating):
                SyncAvatarState();
                if (_viewModel.IsCalculating)
                {
                    StartWheelAnimation();
                }
                else
                {
                    StopWheelAnimation();
                }
                break;

            case nameof(ComparatorViewModel.IsResultRevealed):
                SyncAvatarState();
                break;

            case nameof(ComparatorViewModel.BubbleTitle):
            case nameof(ComparatorViewModel.BubbleText):
                _ = AnimateSpeechBubblePopAsync();
                break;

            case nameof(ComparatorViewModel.ShowCelebrateModal):
                if (_viewModel.ShowCelebrateModal)
                {
                    StartCelebrateAnimations();
                }
                else
                {
                    StopCelebrateAnimations();
                }
                break;
        }
    }

    private void OnCarouselChanged(object? sender, EventArgs e)
        => LayoutCarousel(animate: true);

    private void OnCardsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => SyncCarouselCards();

    private void OnCarouselHostSizeChanged(object? sender, EventArgs e)
        => LayoutCarousel(animate: false);

    private void SyncThemeVisuals()
    {
        var palette = ThemePalette.ForMode(_viewModel.ThemeMode);
        _watermarkDrawable.StrokeColor = palette.Wm;
        _watermarkDrawable.Opacity = (float)palette.WmOpacity;
        WatermarkView.Invalidate();
        HeaderAvatar.AccentColor = palette.Acc;
        CelebrateAvatar.AccentColor = palette.Acc;
    }

    private void SyncAvatarState()
    {
        HeaderAvatar.State = _viewModel.IsAvatarThink
            ? "think"
            : _viewModel.IsAvatarWin
                ? "win"
                : "idle";
    }

    private void SyncCarouselCards()
    {
        var desiredIds = new HashSet<int>(_viewModel.Cards.Select(c => c.Id));

        foreach (var existingId in _cardViews.Keys.Where(id => !desiredIds.Contains(id)).ToList())
        {
            var view = _cardViews[existingId];
            view.CardTapped -= OnCardViewTapped;
            CarouselHost.Children.Remove(view);
            _cardViews.Remove(existingId);
        }

        foreach (var cardVm in _viewModel.Cards)
        {
            if (!_cardViews.ContainsKey(cardVm.Id))
            {
                var view = new ProductCardView { BindingContext = cardVm };
                view.CardTapped += OnCardViewTapped;
                _cardViews[cardVm.Id] = view;
                CarouselHost.Children.Add(view);
            }
        }

        LayoutCarousel(animate: false);
    }

    private void OnCardViewTapped(object? sender, ProductCardViewModel cardVm)
        => _viewModel.PickCardCommand.Execute(cardVm);

    private void LayoutCarousel(bool animate)
    {
        var n = _viewModel.Cards.Count;
        if (n == 0 || CarouselHost.Width <= 0)
        {
            return;
        }

        var centerX = CarouselHost.Width / 2.0 - 74.0;
        var activeIdx = Math.Max(0, _viewModel.ActiveIndex);
        var stepDeg = n <= 2 ? 70.0 : Math.Min(72.0, 360.0 / n);

        for (var i = 0; i < n; i++)
        {
            var cardVm = _viewModel.Cards[i];
            if (!_cardViews.TryGetValue(cardVm.Id, out var view))
            {
                continue;
            }

            double off = i - activeIdx;
            while (off > n / 2.0) off -= n;
            while (off <= -n / 2.0) off += n;

            var ang = off * stepDeg * Math.PI / 180.0;
            var c = Math.Cos(ang);
            var depth = (c + 1.0) / 2.0;

            var tx = Math.Round(Math.Sin(ang) * 104.0);
            var ty = Math.Round(44.0 * (1.0 - Math.Min(1.0, (1.0 - c) / 0.7)));
            var scale = 0.8 + 0.2 * depth;
            var opacity = 0.6 + 0.4 * depth;
            var z = (int)Math.Round(depth * 10.0);

            AbsoluteLayout.SetLayoutBounds(view, new Rect(centerX, 0, 148, AbsoluteLayout.AutoSize));
            AbsoluteLayout.SetLayoutFlags(view, AbsoluteLayoutFlags.None);
            view.ZIndex = z;

            if (animate)
            {
                _ = Task.WhenAll(
                    view.TranslateToAsync(tx, ty, 350, Easing.CubicOut),
                    view.ScaleToAsync(scale, 350, Easing.CubicOut),
                    view.FadeToAsync(opacity, 350, Easing.CubicOut));
            }
            else
            {
                view.TranslationX = tx;
                view.TranslationY = ty;
                view.Scale = scale;
                view.Opacity = opacity;
            }
        }
    }

    private async Task AnimateSpeechBubblePopAsync()
    {
        SpeechBubble.Scale = 0.94;
        await SpeechBubble.ScaleToAsync(1.04, 180, Easing.CubicOut);
        await SpeechBubble.ScaleToAsync(1.0, 140, Easing.CubicIn);
    }

    private void StartWheelAnimation()
    {
        _wheelCts?.Cancel();
        var cts = new CancellationTokenSource();
        _wheelCts = cts;
        _ = RunWheelLoopAsync(cts.Token);
    }

    private void StopWheelAnimation()
    {
        _wheelCts?.Cancel();
        RouletteWheel.Rotation = 0;
    }

    private async Task RunWheelLoopAsync(CancellationToken token)
    {
        try
        {
            RouletteWheel.Rotation = 0;
            await RouletteWheel.RotateToAsync(720, 1350, Easing.CubicInOut);
        }
        catch
        {
            // Ignorar cancelamento.
        }
    }

    private void StartCelebrateAnimations()
    {
        _celebrateCts?.Cancel();
        var cts = new CancellationTokenSource();
        _celebrateCts = cts;

        ConfettiLayer.Children.Clear();
        var palette = ThemePalette.ForMode(_viewModel.ThemeMode);
        Color[] colors = [palette.Btn, palette.Acc, Color.FromArgb("#FFD76A"), palette.Win, Color.FromArgb("#F3C9B0")];
        double[] lefts = [0.06, 0.13, 0.20, 0.27, 0.34, 0.41, 0.48, 0.55, 0.62, 0.69, 0.76, 0.83, 0.90, 0.97];

        for (var i = 0; i < lefts.Length; i++)
        {
            var isRound = i % 3 == 0;
            var piece = new BoxView
            {
                WidthRequest = 10,
                HeightRequest = isRound ? 10 : 14,
                CornerRadius = isRound ? 5 : 2,
                Color = colors[i % colors.Length],
                TranslationY = -20
            };
            AbsoluteLayout.SetLayoutBounds(piece, new Rect(lefts[i], 0, piece.WidthRequest, piece.HeightRequest));
            AbsoluteLayout.SetLayoutFlags(piece, AbsoluteLayoutFlags.XProportional);
            ConfettiLayer.Children.Add(piece);

            var delay = (i % 5) * 180;
            _ = AnimateConfettiPieceAsync(piece, delay, cts.Token);
        }

        _ = AnimateCelebrateBounceAsync(cts.Token);
    }

    private void StopCelebrateAnimations()
    {
        _celebrateCts?.Cancel();
        ConfettiLayer.Children.Clear();
        CelebrateAvatar.TranslationY = 0;
        CelebrateAvatar.Rotation = 0;
    }

    private async Task AnimateCelebrateBounceAsync(CancellationToken token)
    {
        try
        {
            for (var i = 0; i < 2; i++)
            {
                if (token.IsCancellationRequested) return;
                await Task.WhenAll(
                    CelebrateAvatar.TranslateToAsync(0, -10, 300, Easing.SinInOut),
                    CelebrateAvatar.RotateToAsync(2, 300, Easing.SinInOut));
                if (token.IsCancellationRequested) return;
                await Task.WhenAll(
                    CelebrateAvatar.TranslateToAsync(0, 0, 300, Easing.SinInOut),
                    CelebrateAvatar.RotateToAsync(0, 300, Easing.SinInOut));
            }
        }
        catch
        {
            // Ignorar cancelamento.
        }
    }

    private async Task AnimateConfettiPieceAsync(View piece, int delayMs, CancellationToken token)
    {
        try
        {
            if (delayMs > 0)
            {
                await Task.Delay(delayMs, token);
            }

            if (!token.IsCancellationRequested)
            {
                piece.TranslationY = -20;
                piece.Rotation = 0;
                await Task.WhenAll(
                    piece.TranslateToAsync(0, 900, 1100, Easing.Linear),
                    piece.RotateToAsync(360, 1100, Easing.Linear));
            }
        }
        catch
        {
            // Ignorar cancelamento.
        }
    }

    private void OnPriceVisorTapped(object? sender, TappedEventArgs e)
    {
        _viewModel.SelectPriceFieldCommand.Execute(null);
        PriceInput.Focus();
    }

    private void OnQtyVisorTapped(object? sender, TappedEventArgs e)
    {
        _viewModel.SelectQtyFieldCommand.Execute(null);
        QtyInput.Focus();
    }

    private void OnRollsVisorTapped(object? sender, TappedEventArgs e)
    {
        _viewModel.SelectRollsFieldCommand.Execute(null);
        RollsInput.Focus();
    }

    private void OnPriceInputFocused(object? sender, FocusEventArgs e)
        => _viewModel.SelectPriceFieldCommand.Execute(null);

    private void OnPriceInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry && !string.IsNullOrEmpty(entry.Text))
        {
            entry.CursorPosition = entry.Text.Length;
        }
    }

    private void OnPriceInputCompleted(object? sender, EventArgs e)
        => QtyInput.Focus();

    private void OnQtyInputFocused(object? sender, FocusEventArgs e)
        => _viewModel.SelectQtyFieldCommand.Execute(null);

    private void OnQtyInputCompleted(object? sender, EventArgs e)
    {
        if (_viewModel.IsPaperModeVisible)
        {
            RollsInput.Focus();
            return;
        }

        QtyInput.Unfocus();
        _viewModel.CompareCommand.Execute(null);
    }

    private void OnRollsInputFocused(object? sender, FocusEventArgs e)
        => _viewModel.SelectRollsFieldCommand.Execute(null);

    private void OnRollsInputCompleted(object? sender, EventArgs e)
    {
        RollsInput.Unfocus();
        _viewModel.CompareCommand.Execute(null);
    }
}

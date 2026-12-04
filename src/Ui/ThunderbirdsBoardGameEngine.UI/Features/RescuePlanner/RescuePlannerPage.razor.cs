using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner
{
    public partial class RescuePlannerPage
    {
        [Inject]
        private IDisasterCardService DisasterCardService { get; set; } = null!;

        [Inject]
        private ICharacterService CharacterService { get; set; } = null!;

        [Inject]
        private IRescueClientService RescueService { get; set; } = null!;

        [Inject]
        private IRescuePlannerCardOptionsService CardModifierService { get; set; } = null!;

        private IReadOnlyList<SelectionOptionViewModel> _tiles = [];
        private IReadOnlyList<SelectionOptionViewModel> _characters = Array.Empty<SelectionOptionViewModel>();
        private IReadOnlyList<CardModifierViewModel> _fabCardModifiers = Array.Empty<CardModifierViewModel>();
        private IReadOnlyList<CardModifierViewModel> _eventCardModifiers = Array.Empty<CardModifierViewModel>();

        private string? _selectedCardCode = string.Empty;
        private DisasterCardViewModel? _selectedCard;
        private FabCardBonusViewModel? _fabCardBonus;
        private int _disasterSelectionVersion;
        private string? _selectedCharacter = string.Empty;

        private HashSet<string> _selectedBonusKeys = new();
        private HashSet<string> _selectedFabCardKeys = new();
        private HashSet<string> _selectedEventCardKeys = new();

        private CalculateRescueTargetResponseDto? _calculationResult;
        private bool _calculationFailed;
        private bool _isCalculating;

        private bool IsCalculateDisabled =>
            _isCalculating
            || _selectedCard is null
            || string.IsNullOrWhiteSpace(_selectedCharacter);

        protected override async Task OnInitializedAsync()
        {
            _tiles = DisasterCardService.GetAll()
                .Select(card => new SelectionOptionViewModel(card.Code, card.DisplayName))
                .ToList();
            _characters = CharacterService.GetAll();
            _fabCardModifiers = CardModifierService.GetFabCards();
            _eventCardModifiers = CardModifierService.GetEventCards();

            await OnDisasterCardChanged(_tiles.FirstOrDefault()?.Key);
        }

        private async Task OnDisasterCardChanged(string? disasterCard)
        {
            var selectionVersion = ++_disasterSelectionVersion;
            _selectedCardCode = disasterCard;
            _selectedBonusKeys.Clear();
            _calculationResult = null;
            _fabCardBonus = null;

            _selectedCard = !string.IsNullOrWhiteSpace(disasterCard)
                ? DisasterCardService.GetByCode(disasterCard)
                : null;

            if (string.IsNullOrWhiteSpace(disasterCard))
            {
                return;
            }

            FabCardBonusViewModel? bonus;
            try
            {
                bonus = await RescueService.GetFabCardBonusAsync(disasterCard);
            }
            catch (System.Net.Http.HttpRequestException)
            {
                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (selectionVersion == _disasterSelectionVersion)
            {
                _fabCardBonus = bonus;
            }
        }

        private void OnBonusToggled(BonusConditionChanged change)
        {
            if (change.Selected)
            {
                _selectedBonusKeys.Add(change.Key);
            }
            else
            {
                _selectedBonusKeys.Remove(change.Key);
            }

            ClearCalculationState();
        }

        private async Task CalculateRescueTarget()
        {
            if (_selectedCard is null || string.IsNullOrWhiteSpace(_selectedCharacter))
            {
                return;
            }

            _isCalculating = true;

            ClearCalculationState();

            try
            {
                _calculationResult =
                    await RescueService.CalculateRescueTargetAsync(
                        _selectedCard.Code,
                        _selectedBonusKeys,
                        _selectedCharacter,
                        _selectedFabCardKeys,
                        _selectedEventCardKeys);

                _calculationFailed = _calculationResult is null;
            }
            catch
            {
                // HTTP error or other exception occurred
                _calculationFailed = true;
            }
            finally
            {
                _isCalculating = false;
            }
        }

        private void OnCharacterChanged(string? characterCode)
        {
            _selectedCharacter = characterCode;

            ClearCalculationState();
        }

        private void OnFabCardChanged(FabCardChanged change)
        {
            if (change.Selected)
            {
                _selectedFabCardKeys.Add(change.Key);
            }
            else
            {
                _selectedFabCardKeys.Remove(change.Key);
            }

            ClearCalculationState();
        }

        private void OnEventCardChanged(EventCardChanged change)
        {
            if (change.Selected)
            {
                _selectedEventCardKeys.Add(change.Key);
            }
            else
            {
                _selectedEventCardKeys.Remove(change.Key);
            }

            ClearCalculationState();
        }

        private void ClearCalculationState()
        {
            _calculationResult = null;
            _calculationFailed = false;
        }
    }
}

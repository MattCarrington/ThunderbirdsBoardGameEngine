using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.ComponentTests.Factories;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Components;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.GameDashboard.Components
{
    public class ThunderbirdMachinesSegmentTests : BunitContext
    {
        [Fact]
        public void DisplaysMachinesLocationsAndOccupants()
        {
            // Arrange
            var machines = CreateThunderbirds();

            // Act
            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines));

            var rows = cut.FindAll("tbody tr");

            // Assert
            Assert.Collection(
                rows,
                first =>
                {
                    Assert.Contains("Thunderbird 1", first.TextContent);
                    Assert.Contains("South Pacific", first.TextContent);
                    Assert.Equal(
                        ["Scott", "Alan"],
                        first.QuerySelectorAll("[data-character-code]").Select(character => character.TextContent.Trim()));
                },
                second =>
                {
                    Assert.Contains("Thunderbird 2", second.TextContent);
                    Assert.Contains("Europe", second.TextContent);
                    Assert.Contains("Free", second.TextContent);
                });
        }

        [Fact]
        public void DisplaysCorrectAmountOfFreeOccupancySlots()
        {
            // Arrange
            var machines = new ThunderbirdMachinesDashboardViewModel[]
            {
                GameDashboardViewModelFactory.CreateMachine(
                thunderbirdCode: "thunderbird-1",
                thunderbirdDisplayName: "Thunderbird 1",
                characterCapacity: 2,
                occupants: [
                    GameDashboardViewModelFactory.CreateOccupant(
                        characterCode: "scott",
                        characterDisplayName: "Scott"),
                    GameDashboardViewModelFactory.CreateOccupant(
                        characterCode: "alan",
                        characterDisplayName: "Alan")
                ]),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-2",
                    thunderbirdDisplayName: "Thunderbird 2",
                    characterCapacity: 2,
                    occupants: []),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-3",
                    thunderbirdDisplayName: "Thunderbird 3",
                    characterCapacity: 4,
                    occupants: [
                        GameDashboardViewModelFactory.CreateOccupant(
                            characterCode: "gordon",
                            characterDisplayName: "Gordon")
                    ])
            };

            // Act
            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines));
            var rows = cut.FindAll("tbody tr");

            // Assert
            Assert.Collection(
                rows,
                first =>
                {
                    var freeOccupancySlots = first.QuerySelectorAll(".empty-crew-slot");
                    Assert.Empty(freeOccupancySlots);

                },
                second =>
                {
                    var freeOccupancySlots = second.QuerySelectorAll(".empty-crew-slot");
                    Assert.Equal(2, freeOccupancySlots.Count);
                },
                third =>
                {
                    var freeOccupancySlots = third.QuerySelectorAll(".empty-crew-slot");
                    Assert.Equal(3, freeOccupancySlots.Count);
                });
        }

        [Fact]
        public void InvokesMoveRequestedCallbackWhenMoveButtonClicked()
        {
            // Arrange
            var machines = CreateThunderbirds();

            ThunderbirdMachinesDashboardViewModel? callbackParameter = null;

            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines)
                    .Add(component => component.MoveRequested, EventCallback.Factory.Create<ThunderbirdMachinesDashboardViewModel>(this, (machine) =>
                    {
                        callbackParameter = machine;
                    })));

            // Act
            cut.Find("[data-testid='move-thunderbird-1']").Click();

            // Assert
            Assert.NotNull(callbackParameter);
            Assert.Equal("thunderbird-1", callbackParameter!.ThunderbirdCode);
        }

        [Fact]
        public void InvokesTransferRequestedCallbackWhenTransferButtonClicked()
        {
            // Arrange
            var machines = new ThunderbirdMachinesDashboardViewModel[]
            {
                GameDashboardViewModelFactory.CreateMachine(
                thunderbirdCode: "thunderbird-1",
                thunderbirdDisplayName: "Thunderbird 1",
                locationCode: "south-pacific",
                locationDisplayName: "South Pacific",
                occupants: [
                    GameDashboardViewModelFactory.CreateOccupant(
                        characterCode: "scott",
                        characterDisplayName: "Scott"),
                    GameDashboardViewModelFactory.CreateOccupant(
                        characterCode: "alan",
                        characterDisplayName: "Alan")
                ]),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-2",
                    thunderbirdDisplayName: "Thunderbird 2",
                    locationCode: "south-pacific",
                    locationDisplayName: "South Pacific",
                    occupants: [])
            };

            ThunderbirdMachinesDashboardViewModel? callbackParameter = null;

            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines)
                    .Add(component => component.TransferRequested, EventCallback.Factory.Create<ThunderbirdMachinesDashboardViewModel>(this, (machine) =>
                    {
                        callbackParameter = machine;
                    })));

            // Act
            cut.Find("[data-testid='transfer-thunderbird-1']").Click();

            // Assert
            Assert.NotNull(callbackParameter);
            Assert.Equal("thunderbird-1", callbackParameter!.ThunderbirdCode);
        }

        [Fact]
        public void TransferButtonIsDisabledWhenThereAreNoOccupants()
        {
            // Arrange
            var machines = CreateThunderbirds();

            var emptyMachine = Assert.Single(machines, machine => machine.ThunderbirdCode == "thunderbird-2");

            Assert.Empty(emptyMachine.Occupants);

            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines));

            // Act
            var button = cut.Find("[data-testid='transfer-thunderbird-2']");

            // Assert
            Assert.True(button.IsDisabled());
        }

        [Fact]
        public void MoveButtonIsDisabledWhenMachineHasNoOccupants()
        {
            // Arrange
            var machine = GameDashboardViewModelFactory.CreateMachine(
                thunderbirdCode: "thunderbird-4",
                occupants: []);

            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, [machine]));

            // Act
            var button = cut.Find("[data-testid='move-thunderbird-4']");

            // Assert
            Assert.True(button.IsDisabled());
        }

        [Fact]
        public void TransferButtonIsDisabledWhenNoOtherMachineIsCoLocated()
        {
            // Arrange
            var machines = CreateThunderbirds();

            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines));

            // Act
            var button = cut.Find("[data-testid='transfer-thunderbird-1']");

            // Assert
            Assert.True(button.IsDisabled());
        }

        [Fact]
        public void TransferButtonIsEnabledWhenAnotherMachineIsCoLocatedWhenActiveCharacterPresentInTheSameLocation()
        {
            // Arrange
            var machines = new ThunderbirdMachinesDashboardViewModel[]
            {
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-1",
                    locationCode: "south-pacific",
                    occupants: [
                        GameDashboardViewModelFactory.CreateOccupant(
                            characterCode: "scott",
                            characterDisplayName: "Scott")
                    ]),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-2",
                    locationCode: "south-pacific",
                    occupants: []),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-3",
                    locationCode: "south-pacific",
                    occupants: [GameDashboardViewModelFactory.CreateOccupant(
                        characterCode: "gordon",
                        characterDisplayName: "Gordon")]
                )
            };

            // Act
            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines)
                    .Add(component => component.ActiveCharacterCode, "scott"));

            // Assert
            var thunderbirdOneButton = cut.Find("[data-testid='transfer-thunderbird-1']");
            var thunderbirdTwoButton = cut.Find("[data-testid='transfer-thunderbird-2']");
            var thunderbirdThreeButton = cut.Find("[data-testid='transfer-thunderbird-3']");

            // Assert
            Assert.False(thunderbirdOneButton.IsDisabled());
            Assert.True(thunderbirdTwoButton.IsDisabled());
            Assert.False(thunderbirdThreeButton.IsDisabled());
        }

        [Fact]
        public void MoveButtonIsEnabledWhenActiveCharacterIsAboard()
        {
            // Arrange
            var machines = CreateThunderbirds();
            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines)
                    .Add(component => component.ActiveCharacterCode, "scott"));
            // Act
            var button = cut.Find("[data-testid='move-thunderbird-1']");
            // Assert
            Assert.False(button.IsDisabled());
        }

        [Fact]
        public void TransferButtonIsDisabledWhenActiveCharacterIsNotInSameLocation()
        {
            // Arrange
            var machines = new ThunderbirdMachinesDashboardViewModel[]
            {
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-1",
                    locationCode: "south-pacific",
                    occupants: [
                        GameDashboardViewModelFactory.CreateOccupant(
                            characterCode: "scott",
                            characterDisplayName: "Scott")
                    ]),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-2",
                    locationCode: "europe",
                    occupants: []),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-3",
                    locationCode: "europe",
                    occupants: [GameDashboardViewModelFactory.CreateOccupant(
                        characterCode: "gordon",
                        characterDisplayName: "Gordon")]
                )
            };

            // Act
            var cut = Render<ThunderbirdMachinesSegment>(
                parameters => parameters
                    .Add(component => component.Machines, machines)
                    .Add(component => component.ActiveCharacterCode, "scott"));

            // Assert
            var thunderbirdOneButton = cut.Find("[data-testid='transfer-thunderbird-1']");
            var thunderbirdTwoButton = cut.Find("[data-testid='transfer-thunderbird-2']");
            var thunderbirdThreeButton = cut.Find("[data-testid='transfer-thunderbird-3']");

            // Assert
            Assert.True(thunderbirdOneButton.IsDisabled());
            Assert.True(thunderbirdTwoButton.IsDisabled());
            Assert.True(thunderbirdThreeButton.IsDisabled());
        }

        private static ThunderbirdMachinesDashboardViewModel[] CreateThunderbirds()
        {
            return
            [
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-1",
                    thunderbirdDisplayName: "Thunderbird 1",
                    locationCode: "south-pacific",
                    locationDisplayName: "South Pacific",
                    occupants: [
                        GameDashboardViewModelFactory.CreateOccupant(
                            characterCode: "scott",
                            characterDisplayName: "Scott"),
                        GameDashboardViewModelFactory.CreateOccupant(
                            characterCode: "alan",
                            characterDisplayName: "Alan")
                    ]),
                GameDashboardViewModelFactory.CreateMachine(
                    thunderbirdCode: "thunderbird-2",
                    thunderbirdDisplayName: "Thunderbird 2",
                    locationCode: "europe",
                    locationDisplayName: "Europe",
                    occupants: [])
            ];
        }
    }
}

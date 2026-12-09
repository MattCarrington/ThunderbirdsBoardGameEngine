using NSubstitute;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Builders;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.UnitTests.RescuePlanner.Mappers
{
    public class RescueClientMapperTests
    {
        [Fact]
        public void Map_WhenNoBonuses_ShouldMapToViewModel()
        {
            // Arrange
            var responseDto = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 10,
                TotalBonus = 5,
                AppliedDisasterBonuses = [],
                SuccessProbability = 0.2026
            };

            var mapper = CreateMapper();

            // Act
            var result = mapper.Map(responseDto);

            // Assert
            Assert.Equal(10, result.TargetNumber);
            Assert.Equal(5, result.TotalBonus);
            Assert.Empty(result.AppliedDisasterBonuses);
            Assert.Equal(0.2026, result.SuccessProbability);
        }

        [Fact]
        public void Map_WithDisasterCardBonuses_ShouldMapToViewModel()
        {
            // Arrange
            var responseDto = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 15,
                TotalBonus = 8,
                AppliedDisasterBonuses =
                [
                    new() { SourceType = "disaster-card", BonusKey = "bonus-1", BonusValue = 3 },
                    new() { SourceType = "disaster-card", BonusKey = "bonus-2", BonusValue = 5 }
                ],
                SuccessProbability = 0.99999
            };

            var mapper = CreateMapper();

            // Act
            var result = mapper.Map(responseDto);

            // Assert
            Assert.Equal(15, result.TargetNumber);
            Assert.Equal(8, result.TotalBonus);
            Assert.Equal(2, result.AppliedDisasterBonuses.Count);
            Assert.Equal(0.99999, result.SuccessProbability);

            var bonus1 = result.AppliedDisasterBonuses.ToList()[0];
            Assert.Equal("Disaster Card", bonus1.SourceType);
            Assert.Equal("Bonus 1", bonus1.DisplayName);
            Assert.Equal(3, bonus1.BonusAmount);

            var bonus2 = result.AppliedDisasterBonuses.ToList()[1];
            Assert.Equal("Disaster Card", bonus2.SourceType);
            Assert.Equal("Bonus 2", bonus2.DisplayName);
            Assert.Equal(5, bonus2.BonusAmount);
        }

        [Fact]
        public void Map_WithCharacterBonus_ShouldMapToViewModel()
        {
            // Arrange
            var responseDto = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 20,
                TotalBonus = 10,
                AppliedDisasterBonuses =
                [
                    new() { SourceType = "character-ability", BonusKey = "char-bonus", BonusValue = 10 }
                ],
                SuccessProbability = 0.5555
            };

            var mapper = CreateMapper();

            // Act
            var result = mapper.Map(responseDto);

            // Assert
            Assert.Equal(20, result.TargetNumber);
            Assert.Equal(10, result.TotalBonus);
            Assert.Equal(0.5555, result.SuccessProbability);

            var bonus = Assert.Single(result.AppliedDisasterBonuses);
            Assert.Equal("Character Ability", bonus.SourceType);
            Assert.Equal("Char Bonus", bonus.DisplayName);
            Assert.Equal(10, bonus.BonusAmount);
        }

        [Fact]
        public void Map_WithFabCardBonus_ShouldMapToViewModel()
        {
            // Arrange
            var responseDto = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 25,
                TotalBonus = 15,
                AppliedDisasterBonuses =
                [
                    new() { SourceType = "fab-card", BonusKey = "fab-bonus", BonusValue = 15 }
                ],
                SuccessProbability = 0.3333
            };

            var mapper = CreateMapper();

            // Act
            var result = mapper.Map(responseDto);

            // Assert
            Assert.Equal(25, result.TargetNumber);
            Assert.Equal(15, result.TotalBonus);
            Assert.Equal(0.3333, result.SuccessProbability);

            var bonus = Assert.Single(result.AppliedDisasterBonuses);
            Assert.Equal("F.A.B. Card", bonus.SourceType);
            Assert.Equal("Fab Bonus", bonus.DisplayName);
            Assert.Equal(15, bonus.BonusAmount);
        }

        [Fact]
        public void Map_WithEventCardBonus_ShouldMapToViewModel()
        {
            // Arrange
            var responseDto = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 30,
                TotalBonus = 20,
                AppliedDisasterBonuses =
                [
                    new() { SourceType = "event-card", BonusKey = "event-bonus", BonusValue = 20 }
                ],
                SuccessProbability = 0.1234567
            };

            var mapper = CreateMapper();

            // Act
            var result = mapper.Map(responseDto);

            // Assert
            Assert.Equal(30, result.TargetNumber);
            Assert.Equal(20, result.TotalBonus);
            Assert.Equal(0.1234567, result.SuccessProbability);

            var bonus = Assert.Single(result.AppliedDisasterBonuses);
            Assert.Equal("Event Card", bonus.SourceType);
            Assert.Equal("Event Bonus", bonus.DisplayName);
            Assert.Equal(20, bonus.BonusAmount);
        }

        [Fact]
        public void Map_WithUnknownSourceType_ThrowsInvalidOperationException()
        {
            // Arrange
            var responseDto = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 35,
                TotalBonus = 25,
                AppliedDisasterBonuses =
                [
                    new() { SourceType = "unknown-source", BonusKey = "unknown-bonus", BonusValue = 25 }
                ],
                SuccessProbability = 0.987654321
            };

            var mapper = CreateMapper();

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => mapper.Map(responseDto));
            Assert.Equal("Unknown source type 'unknown-source' for applied disaster bonus.", exception.Message);
        }

        private static RescueClientMapper CreateMapper()
        {
            var disasterBonusKeyDefinitionCatalog = Substitute.For<IDisasterBonusKeyDefinitionCatalog>();
            disasterBonusKeyDefinitionCatalog.GetByCode(Arg.Is<DisasterBonusKey>(code => code.ToString() == "bonus-1"))
                .Returns(ReferenceDefinitionFactory.DisasterBonusKey(new("bonus-1"), "Bonus 1"));
            disasterBonusKeyDefinitionCatalog.GetByCode(Arg.Is<DisasterBonusKey>(code => code.ToString() == "bonus-2"))
                .Returns(ReferenceDefinitionFactory.DisasterBonusKey(new("bonus-2"), "Bonus 2"));

            var characterDefinitionCatalog = Substitute.For<ICharacterDefinitionCatalog>();
            characterDefinitionCatalog.GetByCode(Arg.Is<CharacterCode>(key => key.ToString() == "char-bonus"))
                .Returns(ReferenceDefinitionFactory.Character(new("char-bonus"), "Char Bonus"));

            var fabCardDefinitionCatalog = Substitute.For<IFabCardDefinitionCatalog>();
            fabCardDefinitionCatalog.GetByCode(Arg.Is<CardCode>(key => key.ToString() == "fab-bonus"))
                .Returns(ReferenceDefinitionFactory.FabCard(new("fab-bonus"), "Fab Bonus"));

            var eventCardDefinitionCatalog = Substitute.For<IEventCardDefinitionCatalog>();
            eventCardDefinitionCatalog.GetByCode(Arg.Is<CardCode>(key => key.ToString() == "event-bonus"))
                .Returns(ReferenceDefinitionFactory.EventCard(new("event-bonus"), "Event Bonus"));

            return new RescueClientMapper(
                disasterBonusKeyDefinitionCatalog,
                characterDefinitionCatalog,
                fabCardDefinitionCatalog,
                eventCardDefinitionCatalog);
        }
    }
}

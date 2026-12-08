using NSubstitute;
using System.Net;
using ThunderbirdsBoardGameEngine.Client.Core;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.Rules.Client.Interfaces.V1;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.DetermineFabCardBonus.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Services;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.UnitTests.RescuePlanner.Services
{
    public class RescueServiceTests
    {
        private static string DisasterCardCode => "disaster-card-1";

        [Fact]
        public async Task CalculateRescueTargetAsync_WhenResponseIsSuccessful_ReturnsMappedResponse()
        {
            // Arrange
            var parameters = CreateRequestParameters();

            var response = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 10,
                TotalBonus = 5,
                AppliedDisasterBonuses = []
            };

            var apiResult = ApiResult<CalculateRescueTargetResponseDto>.SuccessResult(response, HttpStatusCode.OK);

            var rescueClient = CreateRescueClient(apiResult);

            var service = CreateRescueService(rescueClient);

            // Act
            var result = await service.CalculateRescueTargetAsync(
                parameters.DisasterCardCode,
                parameters.PresentBonusKeys,
                parameters.PerformingCharacterKey,
                parameters.PresentFabCardKeys,
                parameters.ActiveEventCardKeys);

            // Assert
            var viewModel = Assert.IsType<CalculateRescueTargetResponseViewModel>(result);
            Assert.Equal(response.TargetNumber, viewModel.TargetNumber);
            Assert.Equal(response.TotalBonus, viewModel.TotalBonus);
            Assert.Empty(viewModel.AppliedDisasterBonuses);

            var expectedRequest = new CalculateRescueTargetRequestDto
            {
                PresentDisasterBonusKeys = parameters.PresentBonusKeys,
                PerformingCharacterKey = parameters.PerformingCharacterKey,
                PlayedFabCardKeys = parameters.PresentFabCardKeys,
                ActiveEventCardKeys = parameters.ActiveEventCardKeys
            };

            await rescueClient.Received(1)
                .CalculateRescueTargetAsync(
                    Arg.Is(parameters.DisasterCardCode),
                    Arg.Is(expectedRequest),
                    Arg.Any<CancellationToken>()
                );
        }

        [Fact]
        public async Task CalculateRescueTargetAsync_WhenResponseIsNotSuccessful_ReturnsNull()
        {
            // Arrange
            var parameters = CreateRequestParameters();

            var apiResult = ApiResult<CalculateRescueTargetResponseDto>.Failure("Error", HttpStatusCode.BadRequest);

            var rescueClient = CreateRescueClient(apiResult);

            var service = CreateRescueService(rescueClient);

            // Act
            var result = await service.CalculateRescueTargetAsync(
                parameters.DisasterCardCode,
                parameters.PresentBonusKeys,
                parameters.PerformingCharacterKey,
                parameters.PresentFabCardKeys,
                parameters.ActiveEventCardKeys);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetFabCardBonus_WhenResponseIsSuccess_ReturnsFabCardViewModel()
        {
            // Arrange
            var expectedResponse = new FabCardBonusResponseDto
            {
                FabCardCode = "fab-card-1",
                BonusValue = 3
            };

            var apiResult = ApiResult<FabCardBonusResponseDto>.SuccessResult(expectedResponse, HttpStatusCode.OK);

            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == DisasterCardCode),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult);

            var service = CreateRescueService(rescueClient);

            // Act
            var result = await service.GetFabCardBonusAsync(DisasterCardCode);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResponse.FabCardCode, result.FabCardCode);
            Assert.Equal(expectedResponse.BonusValue, result.BonusValue);
        }

        [Fact]
        public async Task GetFabCardBonus_WhenResponseIsError_ReturnsNull()
        {
            // Arrange
            var apiResult = ApiResult<FabCardBonusResponseDto>.Failure("some error", HttpStatusCode.Unauthorized);

            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == DisasterCardCode),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult);

            var service = CreateRescueService(rescueClient);

            // Act
            var result = await service.GetFabCardBonusAsync(DisasterCardCode);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetFabCardBonus_WhenResponseIsNull_ReturnsNull()
        {
            // Arrange
            var apiResult = ApiResult<FabCardBonusResponseDto>.SuccessResult(null, HttpStatusCode.OK);

            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == DisasterCardCode),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult);

            var service = CreateRescueService(rescueClient);

            // Act
            var result = await service.GetFabCardBonusAsync(DisasterCardCode);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetFabCardBonus_WhenCalledMultipleTimesForSameDisasterCard_CallsClientOnce()
        {
            // Arrange
            var expectedResponse = new FabCardBonusResponseDto
            {
                FabCardCode = "fab-card-1",
                BonusValue = 3
            };

            var apiResult = ApiResult<FabCardBonusResponseDto>.SuccessResult(expectedResponse, HttpStatusCode.OK);

            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == DisasterCardCode),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult);

            var service = CreateRescueService(rescueClient);

            // Act
            _ = await service.GetFabCardBonusAsync(DisasterCardCode);
            _ = await service.GetFabCardBonusAsync(DisasterCardCode);
            _ = await service.GetFabCardBonusAsync(DisasterCardCode);

            // Assert
            await rescueClient.Received(1)
                .DetermineFabCardBonusAsync(
                    Arg.Any<string>(),
                    Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetFabCardBonus_WhenFirstResponseFails_SecondResponseReturnsSuccess()
        {
            // Arrange
            var expectedResponse = new FabCardBonusResponseDto
            {
                FabCardCode = "fab-card-1",
                BonusValue = 3
            };

            var success = ApiResult<FabCardBonusResponseDto>.SuccessResult(expectedResponse, HttpStatusCode.OK);
            var failure = ApiResult<FabCardBonusResponseDto>.Failure("some error", HttpStatusCode.InternalServerError);

            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == DisasterCardCode),
                    Arg.Any<CancellationToken>())
                .Returns(
                failure,
                success);

            var service = CreateRescueService(rescueClient);

            // Act
            var result1 = await service.GetFabCardBonusAsync(DisasterCardCode);
            var result2 = await service.GetFabCardBonusAsync(DisasterCardCode);

            // Assert
            Assert.Null(result1);
            Assert.NotNull(result2);

            await rescueClient.Received(2)
                .DetermineFabCardBonusAsync(
                    Arg.Any<string>(),
                    Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetFabCardBonus_WhenDifferentDisasterCardsAreUsed_CallsClientForEachDisasterCard()
        {
            // Arrange
            var disasterCard1 = "disaster-card-1";
            var disasterCard2 = "disaster-card-2";
            var disasterCard3 = "disaster-card-3";

            var expectedResponse1 = new FabCardBonusResponseDto
            {
                FabCardCode = "fab-card-1",
                BonusValue = 3
            };

            var expectedResponse2 = new FabCardBonusResponseDto
            {
                FabCardCode = "fab-card-2",
                BonusValue = 5
            };

            var expectedResponse3 = new FabCardBonusResponseDto
            {
                FabCardCode = "fab-card-3",
                BonusValue = 7
            };

            var apiResult1 = ApiResult<FabCardBonusResponseDto>.SuccessResult(expectedResponse1, HttpStatusCode.OK);
            var apiResult2 = ApiResult<FabCardBonusResponseDto>.SuccessResult(expectedResponse2, HttpStatusCode.OK);
            var apiResult3 = ApiResult<FabCardBonusResponseDto>.SuccessResult(expectedResponse3, HttpStatusCode.OK);

            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == disasterCard1),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult1);
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == disasterCard2),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult2);
            rescueClient.DetermineFabCardBonusAsync(
                    Arg.Is<string>(x => x == disasterCard3),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult3);

            var service = CreateRescueService(rescueClient);

            // Act
            var result1 = await service.GetFabCardBonusAsync(disasterCard1);
            var result2 = await service.GetFabCardBonusAsync(disasterCard2);
            var result3 = await service.GetFabCardBonusAsync(disasterCard3);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.NotNull(result3);

            await rescueClient.Received(1)
                .DetermineFabCardBonusAsync(
                    Arg.Is(disasterCard1),
                    Arg.Any<CancellationToken>());
            await rescueClient.Received(1)
                .DetermineFabCardBonusAsync(
                    Arg.Is(disasterCard2),
                    Arg.Any<CancellationToken>());
            await rescueClient.Received(1)
                .DetermineFabCardBonusAsync(
                    Arg.Is(disasterCard3),
                    Arg.Any<CancellationToken>());
        }

        private static RequestParameters CreateRequestParameters()
        {
            var disasterCardCode = "DISASTER_001";

            var presentBonusKeys = new[] { "BONUS_001", "BONUS_002" };

            var performingCharacterKey = "CHARACTER_001";

            return new RequestParameters(disasterCardCode, presentBonusKeys, performingCharacterKey, Array.Empty<string>(), Array.Empty<string>());
        }

        private static IRescueClient CreateRescueClient(ApiResult<CalculateRescueTargetResponseDto> apiResult)
        {
            var rescueClient = Substitute.For<IRescueClient>();
            rescueClient.CalculateRescueTargetAsync(Arg.Any<string>(), Arg.Any<CalculateRescueTargetRequestDto>())
                .Returns(apiResult);

            return rescueClient;
        }

        private static RescueClientService CreateRescueService(IRescueClient rescueClient)
        {
            var disasterBonusKeyCatalog = Substitute.For<IDisasterBonusKeyDefinitionCatalog>();
            var characterCatalog = Substitute.For<ICharacterDefinitionCatalog>();
            var fabCardCatalog = Substitute.For<IFabCardDefinitionCatalog>();
            var eventCardCatalog = Substitute.For<IEventCardDefinitionCatalog>();

            var mapper = new RescueClientMapper(disasterBonusKeyCatalog, characterCatalog, fabCardCatalog, eventCardCatalog);

            return new RescueClientService(rescueClient, mapper);
        }

        private record RequestParameters(
            string DisasterCardCode,
            IReadOnlyCollection<string> PresentBonusKeys,
            string PerformingCharacterKey,
            IReadOnlyCollection<string> PresentFabCardKeys,
            IReadOnlyCollection<string> ActiveEventCardKeys);
    }
}

Feature: RescuePlanner

	As a player, 
	I want to browse disaster cards by rescue type 
	so that I can plan a rescue from the selected card.

Scenario: Selecting a card shows its details
	Given I navigate to the rescue planner page
	When I select the disaster card "City of Fire"
    Then the selected card details are displayed

Scenario: Player can calculate a rescue target
	Given the disaster "Terror in New York City" is selected
	And the player selects the character "Gordon" 
	And the player marks "Virgil" as being present
	And the player marks "Firefly" as being present
	And the player marks the F.A.B. card "Underwater Sealing Unit" as being played
	And the player marks the event card "The Hood Interferes" as being active
	When the rescue target is calculated
	Then the rescue target should be displayed

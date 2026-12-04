Feature: ReferenceLibrary

	As a player, 
	I want to browse the F.A.B. and Event cards and their effects 
	so that I can understand how and when they can assist during gameplay.

Scenario: Selecting a FAB Card displays its details
	Given I navigate to the F.A.B. cards page
	When I select the F.A.B. card "Powder Compact Radio"
	Then the selected F.A.B. card details are displayed

Scenario: Selecting an Event Card displays its details
	Given I navigate to the Event cards page
	When I select the Event card "Rocket Malfunction"
	Then the selected Event card details are displayed

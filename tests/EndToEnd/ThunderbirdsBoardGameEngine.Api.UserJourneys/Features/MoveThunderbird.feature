Feature: MoveThunderbird

	As a player
    I want to explore and commit Thunderbird movements
    So that the companion application matches the board

Scenario: A player moves a Thunderbird and revisits the game
    Given a new game has been created
    When the player moves "Thunderbird 1" to "Australia"
    Then "Thunderbird 1" should be at "Australia"

Scenario: A player makes an invalid move
	Given a new game has been created
	When the player attempts to move "Thunderbird 1" to "The Moon"
	Then an error should be returned indicating that the move is invalid

Scenario: A machine cannot be moved when a player transfers a character out of it
    Given a new game has been created
    When the player transfers "Alan" to "Thunderbird 2"
    And the player attempts to move "Thunderbird 3" to "Venus"
    Then an error should be returned indicating that the move is invalid

Scenario: A player makes a swap so that they can move a machine
	Given a new game has been created
    When the player transfers "Alan" to "Thunderbird 1"
    And the player attempts to move "Thunderbird 3" to "Mercury"
    Then an error should be returned indicating that the move is invalid
    When the player transfers "Scott" to "Thunderbird 3"
    And the player moves "Thunderbird 3" to "Mercury"
    Then "Thunderbird 3" should be at "Mercury"

Scenario: A move becomes available when the character aboard takes their turn
	Given a new game has been created with the following characters:
		| Character Code |
		| gordon         |
		| virgil         |
		| scott          |
	When the player attempts to move "Thunderbird 2" to "Europe"
	Then an error should be returned indicating that the move is invalid
	When "Gordon" is the active character and ends his turn
	 And the player moves "Thunderbird 2" to "Europe"
	Then "Thunderbird 2" should be at "Europe"

Scenario: A move is no longer available when the character aboard takes their turn
	Given a new game has been created with the following characters:
		| Character Code |
		| gordon         |
		| virgil         |
		| scott          |
	When the player moves "Thunderbird 4" to "Europe"
	Then "Thunderbird 4" should be at "Europe"
	When "Gordon" is the active character and ends his turn
	And the player attempts to move "Thunderbird 4" to "South America"
	Then an error should be returned indicating that the move is invalid
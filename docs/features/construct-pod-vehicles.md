# Construct Pod Vehicles

## Status

In refinement. Initial GameState domain code exists; the full slice is not yet implemented.

## User story

As a player using the Thunderbirds companion app, I want to construct Pod Vehicles so that they are available to support future rescue attempts.

## Scope and decisions

- Technology is an action. This slice lets the player construct one pod at a time; it does not introduce action-point or bonus token accounting.
- ReferenceData defines which pod vehicles exist. GameState owns whether each vehicle is constructed and where it is available in a particular game. The dashboard displays the saved state.
- In standard setup, the Mole starts constructed on Tracy Island. The other pods start unconstructed in Brains’ Notebook. The Notebook represents unconstructed inventory, not a map space. Tracy Island is the named placement; its map space is the South Pacific.
- Construction does not require the active character to be in the South Pacific. The construction itself places the pod on Tracy Island.
- Thunderbird 2 cargo transport is a separate feature: pod loading, carrying, and unloading come first, with FAB 1 and Thunderbird 4 transport as a follow-up increment. Rescue-roll bonuses are also out of scope.

## Acceptance criteria

1. A new standard game starts with the complete pod roster, with the Mole available on Tracy Island and every other pod shown as unconstructed.
2. The player can select an unconstructed pod on the dashboard and construct it. Exactly that pod becomes available on Tracy Island, even when the active character is elsewhere.
3. Constructing an already constructed pod or supplying an unknown pod code is rejected without changing the saved game. The dashboard does not offer construction for pods already built.
4. After a successful construction, reloading or reopening the game shows the same pod as constructed and available on Tracy Island.

## Compatibility with existing saved games

Pod construction is supported for new games. Existing development saves do not need a dedicated upgrade path; start a new game to exercise this feature. This does not remove the need for a database schema migration if persistence requires one.

If an older development save needs to be retained, a one-time backfill can add the standard starting pod roster without altering turn state, machine positions, or character assignments. Never overwrite existing pod state or treat a missing roster as completed setup.

# 0.7.0 renames

## Locations

Shop item locations were renamed to the explicit "* - Item for sale N" form,
following the convention introduced in [0.6.0 renames](./0-6-0-renames.md).
"Swamp Shop Extra" was given the same separator treatment.

| Old name | New name |
|---|---|
| Forest Shop Item for sale 1 | Forest Shop - Item for sale 1 |
| Forest Shop Item for sale 2 | Forest Shop - Item for sale 2 |
| Forest Shop Item for sale 3 | Forest Shop - Item for sale 3 |
| Jar Shop Item for sale 1 | Jar Shop - Item for sale 1 |
| Jar Shop Item for sale 2 | Jar Shop - Item for sale 2 |
| Jar Shop Item for sale 3 | Jar Shop - Item for sale 3 |
| Swamp Shop Item for sale 1 | Swamp Shop - Item for sale 1 |
| Swamp Shop Item for sale 2 | Swamp Shop - Item for sale 2 |
| Swamp Shop Item for sale 3 | Swamp Shop - Item for sale 3 |
| Swamp Shop Extra | Swamp Shop - Extra |

### Removed locations

Goal locations were replaced, and are now carried by `Goal` events:

| Removed location | Replacement event |
|---|---|
| Dungeon 5 - Beat the boss | Dungeon 5 boss beaten |
| Snow - Beat the Unchosen | Unchosen beaten at Snow |

## Items


| Old name | New name | Reason |
|---|---|---|
| Merchant | Town Merchant | The generic "Merchant" item was renamed to "Town Merchant", since each shop now has its own merchant NPC item. |
| Blue Surf | Spirit Surf | "Spirit" is a common theme around the related areas, and better indicates where this item could be useful. |

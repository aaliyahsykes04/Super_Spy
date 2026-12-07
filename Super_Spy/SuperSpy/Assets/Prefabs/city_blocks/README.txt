CITY BLOCKS - Unity import steps (no code needed)

1. Drag the "city_blocks" folder into your Unity Project window (next to the abandoned_building folder).
2. Click city_blocks.obj. In the Inspector:
   - Model tab: tick "Generate Colliders", click Apply.
   - Materials tab: Extract Materials (or use external). If any material looks pink/gray,
     drag the matching PNG from /textures onto its Albedo slot.
3. Drag BOTH objects into the scene at position (0, 0, 0):
   - abandoned_building.obj  (the hero building)
   - city_blocks.obj         (streets, sidewalks, neighbor buildings, props)
   They share the same coordinates, so the hero building drops into its gap automatically.
   Do not add a separate ground plane; the roads and lots are the ground.
4. Spawn the player on Main Street in front of the hero building, around x 10, y 1, z -7.

WHAT'S IN THE CITY (1 unit = 1 meter)
- 4 blocks: the hero block, a block across Main Street, a block across the side street,
  and an open vacant lot (fenced, with shipping containers, barriers, and a half-built shell).
- Main Street (east-west) and Side Street (north-south) meet at a crosswalk intersection.
- Neighbor buildings are plain boxes, 3-8 stories, with a repeating window texture and no interiors.
  The hero building is the only one with a real inside.
- Parked cars, street lamps, and dumpsters for cover. A tall wall around the edge keeps the player in.
- Alleys (3 m) on both sides and behind the hero building so it stands out as the target.

Textures are generated and tileable: free to use however you like.

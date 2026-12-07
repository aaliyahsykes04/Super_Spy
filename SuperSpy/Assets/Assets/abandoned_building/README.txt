ABANDONED SPY BUILDING - Unity import steps (no code needed)

1. Drag the whole "abandoned_building" folder into your Unity Project window.
2. Click abandoned_building.obj in the Project window. In the Inspector:
   - Model tab: tick "Generate Colliders" (so the player can't walk through walls), click Apply.
   - Materials tab: set Location to "Use External Materials (Legacy)" or click
     "Extract Materials", then Apply. The 6 textures in /textures map to the 6 materials.
     If a material shows pink or gray, drag the matching PNG from /textures onto its Albedo slot.
3. Drag the OBJ into the scene at position (0,0,0). One unit = 1 meter.
4. Put your ground plane at y = 0. The ground floor is at y = 0.3.
5. Add the free Unity "Starter Assets - First Person" controller and spawn it at the front entrance
   (around x 10, y 0.4, z -3).

Parts: Walls_Exterior (brick), Walls_Interior (plaster), Floors, Stairs, Roof, Props, Boards.
Textures are generated, tileable and CC0-style: free to use however you like.

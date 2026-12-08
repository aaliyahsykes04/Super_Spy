THUGS - three blocky enemy variants (1 unit = 1 meter, feet at y=0, facing +Z)

  brute     1.90 m  bald, tattooed arms, black tank top, camo pants, gold chain
  hoodie    1.76 m  hood up, red bandana over the face, gray hoodie, jeans
  enforcer  1.83 m  black ski mask and beanie, leather jacket, black jeans

Each variant has three files:
  thug_<name>_aim.obj     both arms out front holding a pistol (muzzle points along +Z) - the one to use in the game
  thug_<name>_idle.obj    arms down - use this right away as a static test enemy
  thug_<name>_tpose.obj   arms out in a T-pose - upload this to Mixamo to rig and animate it

Textures are in /textures (64x64 pixel art scaled to 256x256). In Unity, set each texture's
Filter Mode to Point (no filter) so the pixels stay sharp, Wrap Mode = Repeat, Texture Type = Default.

Mixamo (free Adobe account): https://www.mixamo.com
  1. Zip the tpose OBJ with its .mtl and the texture, then Upload Character.
  2. Place the markers (chin, wrists, elbows, knees, groin) and choose a skeleton without fingers if offered.
  3. Download animations as FBX for Unity (first one "With Skin", the rest "Without Skin").

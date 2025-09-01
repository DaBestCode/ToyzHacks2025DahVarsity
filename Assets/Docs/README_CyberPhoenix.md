CyberPhoenix - README
=====================
This patch adds the CyberPhoenix hero system to the ToyzHacks project.

Files added:
- Assets/Scripts/CyberPhoenix/CyberPhoenixController.cs
- Assets/Scripts/CyberPhoenix/CyberPhoenixPowers.cs
- Assets/Scripts/Common/HealthComponent.cs
- Assets/Scripts/Common/SimpleProjectile.cs

Quick setup steps in Unity:
1) Open your project in Unity (matching editor version recommended).
2) Import the Ready Player Me SDK (if not already present).
3) Create an empty GameObject in the scene named "CyberPhoenix_PlayerRoot".
4) Add a CharacterController component to it.
5) Add a PlayerInput component (Input System package required). Ensure an InputActions asset is assigned that contains a "Powers" action map (Power1..Power4). You can use the ToyzPowersInputBootstrap from the prior patch to add it at runtime.
6) Attach the following scripts:
   - CyberPhoenixController (set references: firePoint, fireballPrefab, wingVFX, dashTrailPrefab, rebirthExplosionPrefab)
   - CyberPhoenixPowers (optional helper)
   - HealthComponent (optional; controller adds one automatically if missing)
7) Create a simple fireball prefab:
   - Sphere, add Rigidbody (isKinematic=false), Collider, SimpleProjectile (damage=12).
   - Save as Assets/Prefabs/Fireball.prefab and assign to CyberPhoenixController.fireballPrefab.
8) Create a small dashTrail prefab (particle or trail) and a wing VFX GameObject, assign them.
9) Assign an Animator (Ready Player Me avatar's Animator) to the controller.animator, and add Animator parameters used:
   - Trigger: "Cast", "Dash", "Rebirth"
   - Bool: "IsFlying"
10) Press Play and test powers:
   - Power1 (Fireball): Q / Gamepad right shoulder / touch primary
   - Power2 (Dash): E / Gamepad left shoulder / touch press
   - Power3 (Flight): F / Gamepad A / touch secondary
   - Power4 (Rebirth manual test): R (or Power4 binding) — passive rebirth also triggers automatically on death once

Notes:
- The project must include the Input System package and PlayerInput usage.
- For mobile, add On-Screen Buttons bound to the Powers action map.
- If you see pink materials, enable URP or convert materials to Standard shader.

HOWTO: Quick test CyberPhoenix locally
-------------------------------------
1) In Unity, create a scene (e.g., CyberPhoenixDemo.unity) or use DaGreatDeityDah scene.
2) Create GameObject -> CyberPhoenix_PlayerRoot
3) Add CharacterController component.
4) Add PlayerInput and either assign an InputActions asset with a 'Powers' map or add ToyzPowersInputBootstrap (from earlier patch) to runtime-add it.
5) Add CyberPhoenixController to the root. Set:
   - firePoint: child transform in front of chest/head.
   - fireballPrefab: create a sphere prefab with Rigidbody + SimpleProjectile.
   - wingVFX: create simple particle system or placeholder GameObject (disabled by default).
   - dashTrailPrefab: small trail or placeholder GameObject.
   - rebirthExplosionPrefab: simple particle prefab.
6) Press Play:
   - Press Q to fire, E to dash, F to toggle flight, R to manually test rebirth (if dead).
7) Observe console and animator triggers; add Animator controller as necessary.

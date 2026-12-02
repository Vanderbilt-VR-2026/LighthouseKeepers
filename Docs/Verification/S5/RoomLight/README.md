# Powered rooms and first-watch route

Day 1 starts with the generator running and only the pipe needing repair. The original bench-wrench pickup and selected recorded lines remain; the on-screen instructions retain their typing effect. Once the pipe is repaired, the radio operator is directed toward Floor 4 while the other keeper receives the code-reader role. Day 2 has pipe and generator faults; Day 3 includes the other stations.

When the lights circuit is powered, textured room surfaces receive a broader lift and one shadowless pooled light illuminates the local keeper's floor. The helmet beams turn off. During an outage, the room fill goes dark and the keeper's headlamp turns on automatically. The shared power state controls both players' lights; no new synced field was added for the visual lighting.

These staged, muted Editor captures were inspected: [powered generator room](f2-powered.jpg), [generator-room blackout](f2-blackout.jpg), and [powered House](house-powered.jpg). They are not headset acceptance or GPU measurements. Check the brightness and contrast while wearing the Quest, and check performance when both players are present.

The Survival soundtrack previously faded to silence for more than 20 seconds in a repeating storm-rest interval. It now continues during that interval and recovers if its active source stops; it still ducks under speech. Music has priority over incidental effects when audio voices are limited.

Both players need **LK-S5-ROOMLIGHT1 / LK-Lab-Coop-v63**. Keep the Editor muted for every Play Mode or test run; do not launch on the headset without the player's request.

Verification: 92/92 focused Edit Mode and 8/8 Play Mode for the Day 1 route; after lighting and music changes, 11/11 focused Play Mode. Full Edit Mode passed 727/732 with the same five known failures as the preceding build (stair clearance, one old caption check, two Campaign sabotage checks and an architecture boundary check). The tests exercise simulated progression, replica state, automatic light transitions and the former music-silence interval; they do not replace a physical two-player playthrough.

The release APK was built from clean source `2c45dce2` and passed package, Quest device, archive and signature checks. At the user's request it was installed on Quest 3, the installed hash matched, and the game was not launched. [Install receipt](quest-install.json). Local APK: `Builds/LighthouseKeepers-RoomLight-2c45dce2.apk`, SHA-256 `50ba6cc447e85a4890275bf4af08a3c80efc3bbb8928bc8602dbc8e4fb6d5a81`.

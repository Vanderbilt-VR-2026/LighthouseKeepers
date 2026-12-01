# Survival first-time opening

A first-time player needed help learning movement, finding the grip button, picking up the walkie and understanding who Owen was. [Playtest notes](../../../Playtests/2026-11-30-hallway-first-time.md).

The briefing explains that Owen is the solo partner and labels the left stick and side grip. The first objective directs the player to walk to the highlighted walkie, then changes to the grip instruction nearby. It gives two reminders if needed. Owen waits for that pickup before explaining the next job. The board says “Floor 3.” The walkie's solid pickup collider is larger because the Quest's near-hand caster ignores triggers; letting go returns it to the right-hip clip and preserves the existing carried lease.

## Evidence

- Muted Editor: 83/83 focused Edit Mode checks passed. The full Edit Mode suite passed 724/729; the same five documented baseline failures remain, with no new failures. Staged Play Mode passed 5/5, including actual briefing navigation, no competing partner job, the Quest-style near-hand caster finding the walkie, pickup/release/re-grip, Owen's wait and subsequent report, objective recall and lighting behavior.
- Two muted Mac Editors joined a Photon crew. Each acquired a separate walkie, released it to the belt, re-gripped and released again; both peers agreed on ownership and carried state. Staged paired generator/valve assignments, flood and guest restart also passed. [Walkie events](walkie-events.jsonl) · [task events](task-events.jsonl) · [fixture](two-peer.py). These use scripted controller positions and inputs; they do not prove Quest reach, voice intelligibility or a full human playthrough.
- Inspected Editor captures: [welcome](welcome.png), [walk to the bench](walk.png), [grip at the walkie](grip.png). They are not headset readability or comfort evidence.

Network versions: `LK-S5-SURVIVALSTART1` / `LK-Lab-Coop-v61`. Both players must update together. The Quest APK was built from clean source `d0df8a7b`, with ARM64, Quest manifest, archive and signature verification. [Build verification](apk-verification.json) · [build receipt](build-receipt.json). Its SHA-256 is `25bff8208ac01cbe19b79e48c076f7e8d676d3ae628e4502b28e743ae4462d63`. At the user’s request the previous game was closed, then this APK was installed on the connected Quest. The installed SHA-256 matches, and the game process was not running after installation. [Install receipt](quest-install.json). A new-player headset run and performance measurement remain pending.

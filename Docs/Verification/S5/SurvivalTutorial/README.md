# Survival introduction

The duty briefing is available from the main watch menu. Day 1 starts with a running generator and a leaking pipe; after the pipe, the crew visits the generator for a restart explanation, then uses the radio and beacon to bring a ship through and rests. Day 2 starts with generator and pipe faults. Day 3 adds radio and beacon faults. The flood multiplier increases by four percentage points of the base rate per day from Day 4; Day 1 remains protected practice.

The generator visit explains the controls while power stays on. It is not a physical restart exercise: the first real restart occurs on Day 2. A two-human crew needs both keepers near the generator for the introduction; solo requires the human player. The existing host snapshot carries completion to the guest.

Survival uses selected existing human-recorded lines for the wrench stroke, pipe repair, a slipped valve, an incorrect code, ship sighting, water danger, premature bed, end of work and flood loss. Spoken lines are queued only while relevant, with spacing and voice-chat priority. The older countdown, status and primer/choke instructions stay silent. The P7 valve recording is excluded pending the flagged bolt/boat listening check. The typed objective remains the primary tutorial.

## Checks

- Muted Unity Editor: 98/98 focused Edit Mode checks for staged rules, objectives, snapshots and captions; 72/72 voice and interaction checks; 21/21 staged progression and voice checks; 55/55 final voice, Survival and briefing checks; and 8/8 Play Mode checks on the generator guidance, briefing reopen, navigation, recorded water warning, wrench tutorial trigger, clearing Owen's old pipe message, lights and walkie pickup. Test runs overlap; these counts are not unique tests.
- The full Edit Mode run passed 727/732, with the same five previously recorded failures: stair-liner clearance, an older story-caption assertion, two Campaign sabotage checks and an architecture dependency check. No new failures appeared.
- Two muted Editors joined a Photon crew. Both saw complementary pipe roles and the same recorded pipe-repair cue, physically visited the running generator with test-teleported rigs, completed the staged radio and ship, and voted at the bunk to wake on Day 2. The generator, pipe, radio and ship were staged and both woke on Day 3. The test muted the Editors' microphones to isolate the recorded cue. [Events](two-peer-events.jsonl) · [Result](two-peer-result.json) · [Fixture](two-peer.py).
- The domain progression tests also stage solo and two-keeper runs through Day 3 and verify the next day and replica snapshot. Neither the scripted Editor test nor the domain tests establish physical hand/controller use, headset comfort, unattended Owen behavior, or a full human playthrough.
- Inspected staged Editor captures: [reopened briefing](briefing-reopened.png) and [generator instruction](generator-lesson.png). They show the text placement and that Owen's old pipe instruction has cleared; the test-teleported camera is obstructed, so these do not establish generator-room visibility or headset readability.

Network versions: **LK-S5-SURVIVALTUTORIAL1 / LK-Lab-Coop-v62**. Both keepers need the same build. Headset readability, instruction pacing, the generator visit, voice levels, real two-player cooperation and sustained Quest performance remain to be checked.

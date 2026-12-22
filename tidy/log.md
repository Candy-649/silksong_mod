# Code tidy log

## 2026-12-22 night, 0823cfb9..86bbdfd7 (what the two met in play, no tidying)

Eleven commits, 0.5.37, in the worktree `merge-more`: the submarine and its hatch (D185, D177), the effects of a partner off the screen (D182), the answer to one's own blow (D183), the bar of a boss for one who comes in (D99), what breaks for one who comes in (D106), the log of a boss that starts no move. One review of the first six commits: six findings, all mended in b6d9cb01. The regression run found one more, in the answer to one's own blow: the steps that a part takes by itself (86bbdfd7).

## 2026-12-22 evening, 8185ce64..0823cfb9 (the answers to the seven questions)

What the user picked of the list below ("改吧" to waits1, clock2, dice1, everyone4 = like a boss room, near5, lead3; "可以" to places3, dice5; lead1 and near3 turned down; the tables of seeds, dice2, stay as they were given no word), 18 commits in the worktree `merge-more`, 0.5.36:
- near5 (75558b72): who stands in a range, a zone, a boss's room, a lift or a cage goes by the place last heard (D137).
- places3 (5fcac393): no creature is put where it would touch the local player, in a chase and at a tell as well (D119).
- lead3 (7d93d2ff): every step that comes while a creature plays a move here by itself waits in its one line, and all are gone through in a frame (D168).
- dice5 (25f08f5c): which child of a group comes out next is rolled in every game.
- everyone4 (dcaf9297, ae0e746b): the 11 arenas with a boss wait by the boss rooms' code, doors shut, the boss not to be hurt (D42).
- dice1 (12fe3240): everything of a room rolls by the room's dice; five lists gone (D115).
- clock2 (e6946736): the flares and the spiked balls go by each game's own creature (D26).
- near3 the other way round (84fc8f8b): one who comes in later is told of every trap that went off (D130).
- out of lead1's talk (06572a20): bosses are run by the game of the player they go after (D174). That they were not was mine, never the user's.
- waits1 (99a44067): a blow is told before what it set off, the five repairs gone (D183).
- by a test (2d64f769): a strike told through a tink does nothing where no strike could reach the thing here (D184).
- the review (two readers, one round: blows and creatures; rooms), each finding looked up in the code: 12 of its 12 findings were right, in c61099ba and 6e526af6. The largest: a blow also says which of the creature's state machines it set off (D183); an arena that the host's save has won shut the other player in (D42); a third player's counts of the room's dice taken over (D115); boulders, mines and a wire for who comes in later (D130).
- by a fight in the lab (bca0f808): a tell of a step that was taken already is known whatever came after it (D109). An old one, from 12-08.
- Tried in two test games over an uneven network, both striking all the time: ten fights with the last two builds (no error of the mod; half of the states 0.0 to 0.1 apart as they ended, nine in ten within 1.3; health never apart longer than 0.22 s), the arenas, the traps, what a tool's kill leaves, the grinders of a room. Packed as 0.5.36 the same evening, as the two were about to play.
- Not tried: `regress.sh` and a death in a fight with the last build; three players, whom the lab can't run.
- Found and left, as the code was so before 0.5.36:
  - A step of one state machine of a creature that comes late puts the speed that the creature had there over a move that another state machine has begun here since: the last boss stood through a dash of 17 and was then put at its end (m-silk, 21:17:02.914, `PutAtSceneHostsStep` for 'Attack Control' 0.02 s into 'Dash' of 'Control', behind a stall of 0.3 s).
  - One of nine grinders of a room went round the other way of the clock's half in the two games (m-grind, 'Buddy2'; 33 of 264 pairs in another state).

## 2026-12-22, dcf52b5e..8185ce64 (one job, one way)

USER 12-22 "感觉很久没有理代码了，这次着重理一些明明可以合并的写法，却分成了不同的实现，比较深奥呢，拿不准就和我一起讨论". Not a run of the workflow: nine readers, each with one family of jobs over the whole code (waits, blows, dice, who is near, rooms' machines and time, places, who leads a move, looks, everyone there), looked for jobs that are done in several ways, whatever they are called. 67 findings; 57 commits (SSMP 471f0e66..8185ce64), the lifts, waits and looks by agents in worktrees of their own, each built and its hooks checked against the game's code (641 before; one new, for two pendulums). 5,600 lines fewer. The list of the ways is D182 now; the workflow's readers look for this too (point 4 of their task).

Done: hooks (HookSet), who a word is for and how the server passes it on, ranges and zones, judging how far a machine is apart, room time and loops, dice of touches, buzzing flights and lists of children, breaks, the record of a blow, blows by no player, the line of words that wait, the store for creatures not out yet, a catch and a hurt told early, putting a creature, resting places, tool checks, first-step words, holding a creature to a player, what is kept off, lifts, newcomers, held events, everyone there, answers of the members, holds of the hero, talkers, looks (ClipPlay, PartOn, Parts, NeedleElement, Lantern, Brew, Maggots, Deliveries, Quiet), the relay's thread, errors told, the parts of a frame, names of actions.

Faults that came to light and were mended with it (none seen in play but by reading): the lightning struck a player outside of its range while the partner stood in it, and a lever turned at a strike from outside (both since 0.5.35, D177); a vent or a dancer that lost a word waited once more; a spool of silk dashed through by the harpoon stood whole in the partner's game; a hurt by a part of the room took the number of the last blow; a summon died of a word of a game that had left; a friend who joined straight into the host's room found doors shut, rings and lanterns as in their own save; a fight or rising water began while a player was still walked in; a room that waited for its trigger never went on after a lost connection; a spike of errors in one look or part said nothing of any other after it.

Left for later, each to be settled with the user (options and a recommendation were put to them on 12-22; BUILT the same evening, see above: clock2, waits1, dice1, everyone4, near5, lead3, places3, dice5; turned down: lead1, near3; not changed: places6, dice2):
- clock2: the flares and the spiked balls of the ward and the stage fights run in every game like the third controller beside them; ShownParts goes (-880 lines). Takes back USER 10-13 "要么就房主投骰子".
- lead1: TURNED DOWN by the user the same evening (D35): a creature is handed over at the start of a catch, an extraction or a strike back instead of its steps being led through the runner; OwnLedMoves goes (-550). A catch is 0.8 s, too short to give and take back.
- waits1: a blow is told before what it set off; the five repairs for "the step came before its blow" go (-200).
- dice1: every machine of the room rolls under the room's name but what is kept out, in the place of a list of seven kinds (-170).
- dice2: the tables of seeds go, the name alone gives the dice (-480). Takes back USER 10-22 "一次性把能投的都投了".
- places5: a fireball that chases is run by the game of the player it chases (-400).
- everyone4: the boss arenas wait as the boss rooms do (-260): only the code, or with doors shut and the boss not to be hurt?
- near3: walk-in traps go off by each game's own look, not by a word (-60). near5: ranges ask the last heard place (D137's rule for touches).
- lead3 = waits4: the parts of a creature go through the steps they missed in one frame too (-110). places3: "not where it would touch the local player" for chases and tells as well. places6: the lava chase reads the grounds that the rescue notes.
- clock5: the last three controllers held for the scene host's word (-200). clock4: one way to make up time (-130). clock9: the rumble by the room's time (-100). dice5: group picks by each game (-50). places4: raft and airships as carriers. everyone7: one list of what each member has had (-190). everyone8: one wording for the questions about something done together (-170).
- looks4: the clothes grab's hand-made stand-in, once the general room figure was seen to show it (slab_16).

Review: three opus-high agents, read only, one round (creatures, blows, dice; waits, lifts, network; looks). Three medium faults and eleven small ones, all from the rework but two, checked and mended at once: two quick touches put the round of a player's own dice one apart for the visit (8084b07f; by a model 49 % of such touches before, 1 % after); a player still walked in started the fight in their own game while the others waited (44ecd3d6); what a teammate throws lit no dark room any more, as the hole that a light makes in the dark was taken for a darkness (11b1a9e2). From before the rework: a friend who joined straight into the room had the lifts of their own save (82065347), and four copies kept the shaman's runes of the local player's crest. Left: with three players, one who comes back into the room of the steel servant while the fight runs waits for one who is still dead. By myself while reading: the wait after a knockback counted one player's way to the server alone (0f3d97ae), and one look that threw stopped the player's own position from going out (7b1e895c).

Tried in two test games over an uneven link (0.5.36 against the 0.5.35 that is out): two boss fights, gulls as someone comes in, creatures after nobody (all as far apart as before; a first run was worthless, as three review agents ran beside it and one game went at 25 to 50 ms a frame); the cogs, vines and seas of five rooms (0.02 to 0.12 s apart, level again within seconds of a stall); cage, platform and carriage, also with a player coming in during a ride; needle, brew, maggots, rage, halo and stand-in as looks, also for one who comes in; what breaks in one game breaks in the other; and how all 1,856 things of 34 rooms picked at random stand 5 s after the second player came in (`rooms.sh`): 29 stood otherwise, 19 with 0.5.35, the difference being birds in the background, swaying nets and vents that had not caught up yet. Found by it and mended: a creature that a player comes in on kept its own speed (3ee8af2e); the first visit of a room rolled the same each time the game was started (7db4af4f); two pendulums swung the opposite way (34b343eb). Not tried: the story lift of under_01 (broken in the test save), a donation with one who quits, three players, a connection lost at a trigger.

Looked at and left: a body in a cocoon hidden by the tiny sprite (looks7: by the common rule it would show nothing until their next clip); one place that forgets what is kept of a creature as its runner changes (each store lets go of it by itself as this game comes to run the room, and every word goes through OnOwnCreature, which drops one of a creature that this game runs); looks10, blows6.

Seen in passing, open: the first visit of a room rolls the same series after every start of the game, as visits count from 1; the roll counts of corpses, of names of the room and of hits are not told to a newcomer (goes with dice1); PrisonCapture.OnPrisonCatch with three players; whether a TriggerEnterEventSubscribe hears EXIT as either player leaves; letting go of a ring while a round with a joining member runs is not told.

## 2026-12-06, 933ed32..b22805f

Fourth run (register D01-D141). Four readers sent 49 findings. Merged, these come to 37 items: 15 picked (11 quiet, 4 visible), 14 later, 4 big, 1 for the user, 2 exceptions written into the register (D82, D36), 1 rejected.

Picked:
- T1 Delete upstream code nothing reaches: SSMP.Fsm.FadeAudio, four EntityType values, the registry's non_acquiring_ranges, UiManager.EnterGameFromMultiplayerMenu, the coroutine bookkeeping of CoroutineCancelComponent, the lift ride's StartedAt
- T2 Delete the client-to-server ServerSettings packet path and the console sender branch of /team, both left without a sender (D105)
- T3 Strip the unread internal_name from the registry, and the Coral Conch Driller's kept name that the mourning giant's own entry made dead (D95)
- T4 The NPC-zone check reads the constant layer of other players' characters, not the first other player's (D136, D37)
- T5 ShownParts goes by ScenePath.GetUnder, and the two log-only PathOf copies become one
- T6 A hurt halves the freeze through the hook's flag, as the Witch bind blow does (D125, D139)
- T7 One send-to-each for the four member-list sends (lift ride, lift move, wish turn-in, members elsewhere)
- T8 SharedDice.NameOwn for the 23 "an own creature rolls under its place" call sites (D109)
- T9 Stale words: copy-era and one-partner comments (FleaBrew, Death), registry field docs, shared dialogue, the mod settings' save-mirror doc
- T10 Put-backs drop the scene-host branch that no creature reaches since every kind is each game's own (D109)
- T11 Delete the arena's 5 s give-up on the scene host's start, which no case reaches (D14, D77)
- T12 visible: race lines name every missing member, not the first of the roster (D37)
- T13 visible: a joiner whose host answers late keeps waiting, with no load of the save unaligned "as on a server nobody hosts" (D105, D36)
- T14 visible: no asking again what is in a room after a room change (D97)
- T15 visible: the older tool effects and the lantern's haze are drawn fainter by the teammate-effects choice like the rest (D120)

Left for later:
- The prison clothes-grab stand-in beside HeroRoomFigure: read a slab_16 grab log for the room figure first, then delete it or make it through HeroCopies.Make and ShowBodyUnlessHidden, D05 (Save/CoopSave.ClothesGrab.cs, Animation/Effects/HeroRoomFigure.cs, HeroChildEffects.cs)
- HeroCopies.Make with a prepare step for the hand-made copies of hero parts, D134 (Animation/Effects/HeroCopies.cs, HeroChildEffects.cs, HeroHarpoon.cs, HeroRoomFigure.cs)
- HeroCopies.SameChild onto an indexed ScenePath under a root (Animation/Effects/HeroCopies.cs, Game/Client/ScenePath.cs)
- NameWhileHidden onto KeptFromDrawing (Animation/Effects/HeroHidden.cs, Util/KeptFromDrawing.cs)
- FsmReader.WayOn: the told catch and the tell from outside look up global ways first, as the game does, D111 (Entity/Action/FsmReader.cs, Save/CoopHits.ThrownCatches.cs, Save/CoopSave.OwnTells.cs)
- One list of the camera-shake actions; check first whether a hold runs CameraRumbleSequence, D91 (Entity/Action/FsmReader.Player.cs, Save/CoopSave.OwnCreatures.cs)
- The prison catch's 30 s and 40 s clocks; check first that every way the cage lets go is followed, D77 (Save/CoopSave.PrisonCapture.cs)
- One rule for who is on the creatures' list (film, cocoon, spawn), D42 (PlayerTargetRegistry.cs, BossRoomCoop.Cutscenes.cs, Save/CoopSave.Rescue.cs, PlayerManager.cs)
- One held step for the wish begin and the delivery end, D110/D40 (Save/CoopSave.WishRead.cs, Save/CoopSave.Deliveries.cs, Save/CoopSave.WishConfirm.cs)
- One HeldHero for the two ControlVersion holds and one taken-by-game test (MinigameCoop.Watching.cs, Save/CoopSave.WishConfirm.cs, Save/CoopSave.Deliveries.cs)
- The nested try/catch blocks of the send loop under its one catch; a throw in HeldAfterRenewal must still count as not connected, D77 (Networking/UpdateManager.cs)
- The pause menu onto the backpack's _keepTimeRunning; needs the game's pause call checked, D68 (Game/Client/PauseManager.cs)
- Three Chinese lines that say 同步 or 消息, D63 (Save/CoopSave.Check.cs, Save/CoopSave.Deliveries.cs, Save/CoopSave.PrisonCapture.cs)
- The server's relay of co-op updates without a new list and closure per update, with the per-target copy weighed, D69 (Game/Server/ServerManager.cs, Networking/Server/ServerUpdateManager.cs)
- big: the partner's pins and tacks under ToolCopies, then the four effect classes, ToolPlacements and the tink bridge out, D08/D09, 3 commits (Animation/Effects/Tools/*, AnimationManager.cs, Save/CoopHits.cs)
- big: one SaidAgain helper for the seven sub-effect resends, D02, 2 commits plus a talk with the user (HeroHidden.cs, HeroRoomFigure.cs, HeroChildParticles.cs, HeroHit.cs, HeroDust.cs, HarpoonRingLook.cs, HeroHarpoon.cs)
- big: lift, lava and carriage words aged by both round trips, and LiftDrive sent on a change only, D49, 2 commits and three wire layouts (Save/CoopSave.LiftReplay.cs, CoopSave.LavaChase.cs, CoopSave.Carriage.cs, CoopSave.RoomClocks.cs)
- big: MemberHolds for the kinds held while anyone holds them, D48, about 6 commits (Save/CoopSave.PullRings.cs, CoopSave.WorldTriggers.cs, CoopSave.TollBenches.cs, CoopSave.SpikedCogs.cs, CoopSave.Trapdoors.cs)

For the user:
- The challenge made here gives up after 3 s while the local player is still in the air or healing (D127). USER 12-06 "乙": no limit, until the intro turns the player to the boss or ends; built ec8df22, with the always-true SpotPath test gone.

Rejected: 1 (the server's copy of a co-op save update onto CoopSaveUpdate.Copy(), which copies every list once more per relayed update on the host's game, D69; the two field lists match today).

Register wording to look at (not changed in this run): D10 still says the figure is on layer 0 (D136 replaced it); D02's exception still says it is unknown whether the uncounted path is on purpose; D25's Now still says start picks wait for the scene host (D115 replaced it); D118's exception should point at D49; D109 names GrabFeltBy, which D126 lists as an old-way name; D95's kept names (T3 changes them).
After the review these were put right: D10 (the layer is D136's), D25 (start picks are D115's), D118 (points at D49), D109 (the part grab is D126's). D02 stays, as nothing new is known of the uncounted path; D95 stays, as T3 kept the Coral Conch Driller's name.

Review (one round): 1 medium, 4 low, all fixed, none reverted.
- medium 6dbf9e0: with three players, a scene host that left as a start was asked answered nothing, and the player who took the room over outside the gates started nothing; with the 5 s give-up gone the one behind the gates waited for good. Fixed by an ask of whoever runs the room now, on the transfer the server sends everyone in the room (2e6b3af; D123).
- low 00c306c: the beam shot still drew at full strength; the poisoned brew's trail was faded once on the trail its pieces are made of, so their pictures showed in full and the strength stayed what it was when made. Fixed by FaintEachTime on both copies of the shot and on the trail, whose pieces take the way along and draw as they come out (b7b7aa2; D120).
- low 2b20894: the race line after racing alone left out members checked in but in another room. Fixed: both lines that say who is gone name everyone not in the room (4e6ef2f).
- low 2aa4f49: on the mod's own resends (UDP), two answers of a room lost in a row kept the older. Fixed: resent data merged the oldest first, a collection in made order, of the rest the newest kept (2524d9f; D97).
Change lines a703571. SSMP pushed b22805f..ec8df22.

The four big items, built the same day at USER 12-06 "那四个改动也改？" "做吧", each with one review round (all findings fixed or judged not real, none reverted):
- D48 MemberHolds: ad7a08a, 6cd475f, ae340d3, 6411a46, 48f223e, 5c2902a; review 4ef6177 (holds let go of as the local game loses the server and as any member drops).
- D49 word ages and the carriage: d4ba098, 3e1a5ef; review 213f23d (drive sent only for the local driver and as it stops; a word of a stop is a place).
- D08/D09 pins and tacks under ToolCopies: e344a47, b3f1f76, 65fa6ea; review a30444f (struck-back flight, no own break time, broken is not stuck, piercers, numbers read as the change goes, tack facing, foreign attacks).
- D02 looks in every update (USER chose 乙; the hit and the dust of an instant go once with the move, the needle stays a hero part): 4f78a47, 2429ce1..8eba83c; review a6be10c (one holder per ring, missing rings and figures looked for every 3 s). D02's exception is settled with it.
Change lines 4ce6e7e. SSMP pushed ec8df22..4ce6e7e.

## 2026-11-12, cd45757..933ed32

Third run (register D01-D105). At the user's word ("只整上次之后的有什么用，上次理过也没把这个问题揪出来啊") the readers searched the whole code, not only the commits since cd45757, and followed every hidden backstop (an else, an expiry, a "never came" branch) to what still reaches it. Four readers sent 48 findings. Merged, these come to 40 items: 15 picked (7 quiet, 8 visible), 11 later, 9 big, 2 for the user, 3 exceptions written into the register (D14 with a pointer from D45, D53, D74), 0 rejected.

Picked:
- T1 Delete the upstream code nothing reaches: SSMP.Fsm.Rotate, FollowObject, HazardRespawnComponent.ClimbRespawnOffset, the Concurrency folder, CompoundCondition, four Util methods and the PlayerDeath receive case
- T2 Delete the unreferenced upstream mod menu, its setting attribute and 29 uses, SettingsEntryInterface, the radio button box and LoginResponse
- T3 Take the echo-wait checks out of the catch paths, which can no longer wait for an echo (D35)
- T4 Stale words: catches stopping because the scene host did not take them (D35), the rescue wait of 45 s (D12), the relay renewal doc, the CurrentSave warning on every join
- T5 One StableHash for the eight FNV-1a copies, bit-identical at each site
- T6 SkinManager's sheet names from one SlashPictures.SheetsOf (D05)
- T7 Hornet's skins last and the Customizer folders in one place (D05)
- T8 visible: four chat lines - the rescue line for any number down (D37), the save-key line without the version (D56), /addon list in Chinese (D62), /help in plain gold (D100)
- T9 visible: the map position said again while still (D03)
- T10 visible: a boss's last blow shown on the scene host's figure by the data's sender, not "the one other player" (D37, D17)
- T11 visible: the scene host's FSM numbers kept off a combo the copy plays by itself (D102)
- T12 visible: the copy of the partner's pale nails fires on the owner's word, targeted or not, with one fallback (D09)
- T13 visible: a catch played here when nobody can be sent it, not let go (D35, D14)
- T14 visible: whatever else the copy runs here gives way to a catch of the local player, in PlayHere, and nothing is sent of one it can't play (D35, D98, D14)
- T15 visible: a catch judged from where the copy shows the creature, not after taking in what it is behind with (D102, D14; a D80 exception)

Left for later:
- A second input on the FSM that plays a catch (a wound by the player's own tool) resets the catch; check first in the FSMs whether any catch state takes a wound, D14/D77 (SSMP/Game/Client/Entity/Entity.RunHere.cs, Entity.Struck.cs, Save/CoopHits.cs)
- Wakes, signs, tools and struck parts that lead the copy into a choice of its next move only sent, as wounds are since c990e43, D14/D25 (Entity/Entity.Struck.cs, Save/CoopHits.cs, Save/CoopHits.Signals.cs)
- One ScenePath.Under/FindUnder for the three "path of a part" copies; shown parts go by numbered names as told parts do (Save/CoopSave.ShownParts.cs, Save/ToldParts.cs, GamePatcher.Senders.cs, ScenePath.cs)
- RollAlike of the flock flyers onto ThrownThings.Seed/Rolling, D27 (Entity/EntityManager.cs, Save/ThrownThings.cs)
- Lift, carriage and lava copies aged by both sides' RTT, one MessageAge helper, a field in three wire layouts, D49 (Save/CoopSave.LiftReplay.cs, CoopSave.Carriage.cs, CoopSave.LavaChase.cs, CoopSave.RoomClocks.cs)
- One HeldHero for the three ControlVersion holds and one taken-by-game test, D87 (MinigameCoop.Watching.cs, Save/CoopSave.WishConfirm.cs, Save/CoopSave.Deliveries.cs, BossRoomCoop.Endings.cs)
- One rule for who is on the creatures' list (film, cocoon, spawn), visible for a player stood up during their film, D42/D19 (PlayerTargetRegistry.cs, BossRoomCoop.Cutscenes.cs, Save/CoopSave.Rescue.cs, PlayerManager.cs)
- One FsmUtilExt.EventFieldsOf for four event-field scans; check the base-class walk finds nothing new, D69 (BossRoomCoop.Events.cs, Save/CoopSave.PacedMachines.cs, GamePatcher.NpcZones.cs, Save/ToldParts.cs)
- The pause menu onto the backpack's _keepTimeRunning, D68; first find which pause call stops time (Game/Client/PauseManager.cs, ClientManager.cs)
- One boss test for the health bars and the boss rooms, D30 (Ui/EnemyHealthBars.cs, BossRoomCoop.cs)
- The inner try/catch blocks of the send loop under its one catch, D77; check what a Steam call there throws (Networking/UpdateManager.cs)
- big: a talk's end judged as a late input is (taken where the host's FSM left its state by its own ways), and a refused talk frees the talker at once with an answer, not after 15 s, D14/D53, 2-3 commits (Entity/Entity.TalkHere.cs, Entity.HandOver.cs, Save/CoopHits.cs)
- big: the partner's pins and tacks under ToolCopies, with the hero's touch on a tack copy out, then the four effect classes, ToolPlacements and the tink bridge out, D08/D09, 3 commits (Animation/Effects/Tools/*, AnimationManager.cs, Save/CoopHits.cs)
- big: HeroCopies.Silence for the five hand-made copies plus the harpoon needle and ring thread, then HeroCopies.Make with a prepare step, D07/D05, 2 commits (HeroCopies.cs, HeroChildEffects.cs, HeroHarpoon.cs, HeroDust.cs, HeroRoomFigure.cs, Tools/ToolCopies.cs)
- big: one SaidAgain helper for the seven sub-effect resends, D02, 2 commits plus a talk with the user (HeroHit.cs, HeroHarpoon.cs, HarpoonRingLook.cs, HeroChildParticles.cs, HeroDust.cs, HeroHidden.cs, HeroRoomFigure.cs)
- big: one ordered hook on Fsm.ProcessEvent for the eight detours, D69, 4-6 commits (Ui/EnemyHealthBars.cs, ArenaCoop.BossArenas.cs, BindCoop.cs, BossRoomCoop.cs, HudWatch.cs, Save/CoopHits.Signals.cs, Save/CoopSave.cs, Save/CoopSave.FsmLift.cs, Hooks/EventHooks.cs)
- big: delete SSMPServer, D105, 1-2 commits, about 1200 lines (SSMPServer/, SSMP.sln, .github/workflows/build.yml, SSMP/SSMP.csproj)
- big: full synchronisation as the only mode, about 55 branches, 2-3 commits after SSMPServer (ClientManager.cs, ServerManager.cs, ModServerManager.cs, ServerInfo.cs, ArenaCoop*.cs, BossRoomCoop*.cs)
- big: delete the Steam P2P transport, D57, one commit of about 1000 lines (Networking/Transport/SteamP2P/*, ClientManager.cs, ModServerManager.cs, TransportType.cs)
- big: delete the upstream save mirror, 1-2 commits after SSMPServer (Save/SaveManager.cs, SaveDataMapping.cs, Server/Save/*, CopySaveCommand.cs, EncodeUtil.cs, SaveUpdate.cs, ServerInfo.cs, ClientManager.cs, ServerManager.cs, ClientUpdateManager.cs)

For the user:
- The room state taken in after a 3 s gap, from before reliable data was resent in order: delete it, or keep it (D80, D77; large if deleted)
- The scene host switching its creature off while it holds the client's player: hold the switch-off until the catch is through, or let it end the catch (D102 against D14's 11-12 sentence)

Rejected: 0.

Register wording to look at (not changed in this run): T15 adds to D80's exceptions that a catch of the local player does not take in first what the copy is behind with; T13 and T14 change no rule's words, but D35's "Now" could say a catch also plays when nobody can be sent it; D02's exception still says it was not recorded whether the uncounted path is on purpose.

Commits: T1 a47b11d, T2 f96da01, T3 725676e, T4 6f4fad1 (its last point, the CurrentSave warning, left out: no log line is taken out), T5 e9e0cd0, T6 e31f95d, T7 5bbee0f, T8 a8e31c3, T9 198af8e, T10 a7e3df4, T11 0b378c5, T12 8c3b790, T13 d22cae3, T14 67c0058, T15 f89dc61.

Review (one round): one high finding - a catch played with nobody to send it to (d22cae3) held the player for good once this game took the room over, as the room's own creature went on from the scene host's last state, which never had the catch: fixed in cbeab67, the takeover goes on with a catch the copy plays by itself from the copy's state (D35 now says so). Three low: the give-way of 67c0058 came before looking whether the catching FSM takes the catch, and ended a move without catching it up, fixed in 7b21fdf; the reading of a catch's told values off a touch was dead, deleted in 040d349; the relay renewal's words named ReliableNumbering as UpdateManager's, fixed in 040d349. CHANGES accbbfe; checklist t533-t541.

## 2026-11-08, f207047..9dda11a

Second run (157 commits, register D01-D97). Four readers sent 53 findings. Merged, these come to 46 items: 10 picked (6 quiet, 4 visible), 19 later, 9 big, 1 for the user, 5 exceptions written into the register (D09, D40, D42, D58, D77), 2 rejected.

Picked:
- T1 Delete the hero animator's ProcessEvents handler and its hook, which only made garbage and debug lines, and the lift ride's StartedAt that nothing reads
- T2 Drop the skin look's DressesHer flag and ShownColour, kept only for a colour that an older build sends under a skin (D56)
- T3 One fallback for the late copy of the song glow in HeroChildEffects: LookAgain out (D77), and its words say which parts are watched, with the unreachable ByCharacterClips return out (D01)
- T4 HeroPartClips and HeroRoomFigure onto EventHooks.SpriteAnimatorPlay instead of their own hooks on tk2dSpriteAnimator.Play (D69)
- T5 Four log-only try/catch blocks out, around sends and the boss fight start events (D77)
- T6 Stale words: the wish board summary (D40), the /copy reason (D36), the Anticipation doc (D22)
- T7 visible: the copy of the partner's memory-tool crystal no longer rolls its own tilt and look when the partner's change is lost (D09)
- T8 visible: the partner's hunter/witch/cloakless dash stab shows their needle's element (D04)
- T9 visible: the upstream /debug command out (D71)
- T10 visible: the temporary /0-/2 chat lines name the fights by place, not by boss (D63)

Left for later:
- RollAlike of the flock flyers onto ThrownThings.Seed/Rolling, D27; their rolled starts move in both games alike (SSMP/Game/Client/Entity/EntityManager.cs, Save/ThrownThings.cs)
- One StableHash for the eight FNV-1a copies, bit-identical per site (Save/ThrownThings.cs, SharedDice.cs, CoopAttackCheck.cs, CoopStateCheck.cs, CoopSave.RoomClocks.cs, Entity/Component/PartsComponent.cs, Entity/EntityProcessor.cs)
- One ScenePath.Under for the five "path of a part under an object" copies (Entity/Action/EntityFsmActions.cs, Save/ToldParts.cs, Save/CoopSave.ShownParts.cs, Entity/LetGoParts.cs, GamePatcher.Senders.cs)
- One FsmUtilExt.EventFieldsOf for the six cached event-field scans; their binding flags differ (base-class privates), so check what each finds (Save/ToldParts.cs, CoopSave.PacedMachines.cs, GamePatcher.NpcZones.cs, BossRoomCoop.Events.cs, Entity/Action/EntityFsmActions.Effects.cs, Entity/Entity.LateWounds.cs)
- One FsmUtilExt.SubFsmOf for the three RunFSM field reads (EntityFsmActions.Effects.cs, BossRoomCoop.HeartEnds.cs, Save/CoopSave.Interactions.cs)
- HeroPartOnFigure finds the scene host's figure by the data's sender, not TheOtherPlayer, visible for 3+, D37 (Entity/Action/EntityFsmActions.cs, PlayerTargetRegistry.cs)
- Lava chase, lift and carriage aged by both sides' RTT as RoomClocks is, a wire field in three updates, D49 (Save/CoopSave.LavaChase.cs, CoopSave.LiftReplay.cs, CoopSave.Carriage.cs, CoopSave.RoomClocks.cs)
- SendLiftRide onto SendToRoomMembers, and one SendTo for the member loops (Save/CoopSave.LiftReplay.cs, CoopSave.cs, CoopSave.Lifts.cs, CoopSave.WishTalk.cs)
- One FsmUtilExt.TakesEvent/StateOnEvent for the seven copies; check PlayMaker's global-or-own order for the two that read the target (ArenaCoop.MemoryEnds.cs, Save/CoopSave.PullRings.cs, BossRoomCoop.CatchUp.cs, Save/CoopSave.ShownParts.cs, Save/ToldParts.cs, Save/CoopSave.PacedMachines.cs, BindCoop.cs)
- One HeldHero for the three ControlVersion holds; the ending watch gains the taken-by-game and bench checks, D87 (MinigameCoop.Watching.cs, Save/CoopSave.WishConfirm.cs, Save/CoopSave.Deliveries.cs, BossRoomCoop.Endings.cs)
- Race lines name every missing member, visible for 3+, D37 (Save/CoopSave.Races.cs)
- GetWishTalkAbsence onto GetMissingMemberNames / one absence rule, D40 (Save/CoopSave.WishTalk.cs, CoopSave.WishBoard.cs)
- The two PathOf copies onto ScenePath.Get (Save/CoopSave.Rescue.cs, Save/WishDrops.cs, Save/CoopSave.Hurts.cs)
- The Customizer active.txt names in one place (Skin/OwnSkin.cs, Skin/SkinMods.cs, Skin/AtlasSlashes.cs)
- Delete the unreferenced upstream ModMenu, ModMenuSettingAttribute (and its 29 uses), SettingsEntryInterface, RadioButtonBox and LoginResponse, one commit (Ui/Menu/*, Ui/SettingsEntryInterface.cs, Ui/Component/*RadioButtonBox*.cs, Networking/Packet/Data/LoginResponse.cs, Game/Settings/ServerSettings.cs)
- Delete the unused Concurrency folder, CompoundCondition, four Util methods and the PlayerDeath receive case, one commit (SSMP/Concurrency/*, Util/CompoundCondition.cs, FileUtil.cs, FsmUtilExt.cs, GameObjectUtil.cs, MonoBehaviourUtil.cs, Networking/Packet/Update/ClientUpdatePacket.cs)
- The pause menu onto the backpack's _keepTimeRunning, D68; first make sure the pause menu stops time through SetPausedState (Game/Client/PauseManager.cs)
- The inner try/catch blocks of the send loop (renewal hold, stall notice, ping, link watch) under its one catch, D77; check first what a Steam call there throws and how often (Networking/UpdateManager.cs)
- One boss test for the health bars and the boss rooms, D30; needs the game data to tell whether the six named bosses sit under a boss scene (Ui/EnemyHealthBars.cs, BossRoomCoop.cs)
- big: the partner's pins and tacks under ToolCopies, then the four effect classes, ToolPlacements and the tink bridge out, D08/D09, 3 commits; weigh with the user first (Animation/Effects/Tools/*, AnimationManager.cs, Save/CoopHits.cs)
- big: build D95, room objects with no health are not a creature's entity, one predicate for five askers, the traps checked one by one, 4-6 commits (Entity/EntityProcessor.cs, EntityRegistry.cs, Entity.cs, Action/EntityFsmActions.cs, Entity.RunHere.cs, BossRoomCoop.cs, Resource/entity-registry.json)
- big: build D27, the table of pre-rolled seeds for 12 RollByName and 3 RollAs users, 6-7 commits (Save/SharedDice.cs and its users)
- big: start picks found from the FSMs instead of the one-row table, D30/D25, 2-3 commits and a census (Save/CoopSave.StartPicks.cs)
- big: delete SSMPServer as the user ruled 11-01, 1-2 commits, about 1200 lines (SSMPServer/, SSMP.sln, .github/workflows/build.yml, SSMP/SSMP.csproj)
- big: full synchronisation as the only mode, about 50 branches, 2-3 commits after SSMPServer (ClientManager.cs, ServerManager.cs, ModServerManager.cs, ServerInfo.cs, ArenaCoop*.cs, BossRoomCoop*.cs)
- big: delete the upstream save mirror, 2-3 commits after SSMPServer (Save/SaveManager.cs, SaveDataMapping.cs, ClientManager.cs, ServerManager.cs, ClientUpdateManager.cs, CopySaveCommand.cs, EncodeUtil.cs, BenchCoop.cs)
- big: delete the Steam P2P transport, D57, one commit of about 1000 lines (Networking/Transport/SteamP2P/*, ClientManager.cs, ModServerManager.cs, SteamRelayLoopbackChannel.cs, TransportType.cs)
- big: one ordered hook on Fsm.ProcessEvent for the six detours, D69, 4-6 commits (HudWatch.cs, BossRoomCoop.cs, BindCoop.cs, ArenaCoop.BossArenas.cs, Save/CoopHits.Signals.cs, Save/CoopSave.cs, Hooks/EventHooks.cs)

For the user:
- Which of the host's two stall notices stay ("X 好像卡了"/"恢复了" at 1.5 s and "连接断了"/"重新连上了" at 10 s), D58/D97

Rejected: 2 (the renewal docs, which say what the transport does and are still right; HudWatch's two catches, at the making and the body of a hook, which D77's exceptions keep).

Register wording to look at (not changed in this run): D73 names `PlayerManager.ShownColour`, which is `SkinLook.ShownColour` and goes with T2, with "whatever colour an older build sends"; D22 names `CanMoveTheCreature(FsmState)`, replaced by `RunKinds`/`KindsOf` (fb497f3); D41's exception names `TryHoldDialogueEnd`, gone, the Waiting/Done sets being on `BossRoomCoop.SharedDialogue`; D08's "Also" says the crystal copy goes on by itself after 1.5 s, and after T7 it no longer rolls then; the user's 11-01 ruling to delete SSMPServer has no entry; D71 loses /debug after T9.

Outcome: 8 committed in SSMP (59ffae1, 9108b49, e62a43f, 4b4f962, 556451b, 3ca8ceb, c1fffec, 4095790), each built; 2 skipped: T1, whose handler also holds upstream's unconditional warning of out-of-range frames, which would go unlogged; T5, whose catches D77's exceptions keep (the only catch of a hook body, and 8002ff4 kept the raises of events into the save). The review found nothing high or medium and two low things, both mended: 556451b let a crystal copy made fresh, whose first change from the thrower was lost, show the prefab's look 0, which is no clip (reverted 011e9c2, an exception in D09); /2's Chinese lines said the door, where it puts players at the fight's start (cd45757). INSTALL 8dd3d36 (two entries, 0.4.157). Run: 9 agents, 60 minutes, 2.1 M subagent tokens.
Next run: since cd45757.

## 2026-11-01, 5f0922a..86431a4

First run against the register (decisions.md D01-D71). Four readers sent 46 findings. Merged, these come to 39 items: 10 picked (8 quiet, 2 visible), 17 later, 5 big, 3 for the user, 3 exceptions written into the register (D16, D17, D25), 1 rejected.

Picked:
- T1 Delete members that nothing reaches (PlayerManager.UpdateInterpolations and the empty Initialize, AnimationManager.EffectDistanceThreshold, CoopHostSync.CompareProgress, CoopSave.IsCheckedMember, ServerSaveData.IsSteelSoul, TextComponent.GetPreferredWidth, SpawnEntityGameObject's spawningType)
- T2 Delete the PlayerDeath packet path that nothing sends, and the returning-host rule only it fed (LastHostedScene)
- T3 Delete the lockstep hold on a boss's shared dialogue (D41)
- T4 Delete the BounceLook/DeathLook handlers and the DeathLook value (D45, D56)
- T5 Drop the "older build" and "new ones go at the end" reasons from the wire enums and lists (D56, with the Death.cs non-lethal words, D12)
- T6 Reword the save-pairing words and mark the eight pairing kinds unused (D36)
- T7 Reword the co-op key's docs and the CoopSave summary to the rescue-only key (D55)
- T8 Read and write bit flags from a cached value array (D69)
- T9 visible: PvP and compass setting messages in both languages, with the compass message that said the opposite fixed (D62, D63)
- T10 visible: the partner-name fallback says 队友 in a Chinese game (D62)

Left for later:
- Witch crest dash slash copy without the partner's needle element, visible, D04 (SSMP/Animation/Effects/DashSlash.cs, SlashBase.cs)
- Remove the upstream /debug command, visible, D71 (SSMP/Game/Command/Client/DebugCommand.cs, ClientManager.cs)
- Drop PartnerKey/PartnerName/TakeOverPartner/PairedUtc from the save marker and name every member, visible for 3+, D36/D37; check first whether old markers on disk still need TakeOverPartner (SSMP/Game/Client/Save/CoopSaveData.cs, CoopSave.cs, CoopSave.Check.cs, CoopSave.HostSync.cs, CoopSave.Checkpoint.cs, CoopSave.Races.cs)
- Lava chase sample aged one way with the sender's RTT, D49; do it with the lift and carriage ageing as one helper (SSMP/Game/Client/Save/CoopSave.LavaChase.cs, CoopSave.RoomClocks.cs, CoopSave.LiftReplay.cs, CoopSave.Carriage.cs)
- D01 census of the parts still sent by message that 8880b9b did not list (ring thread, Parry DashBurst, two bind halos, Pt QuickCraft, Wallslide Dust, HeroDust kinds); needs the hero FSMs read while the game is closed (SSMP/Animation/Effects/HeroChildEffects.cs, HeroChildParticles.cs, HeroDust.cs)
- HeroChildEffects summary still says every part is watched, plus the unreachable ByCharacterClips return, D01 (SSMP/Animation/Effects/HeroChildEffects.cs)
- One FsmUtilExt.TakesEvent for the five "does this FSM go anywhere on this event" copies (BossRoomCoop.CatchUp.cs, ArenaCoop.MemoryEnds.cs, CoopSave.PullRings.cs, CoopSave.ShownParts.cs, ArenaCoop.cs)
- One "on another player's screen" helper for the camera check and the act-3 buff (GamePatcher.CameraChecks.cs, GamePatcher.BlackThread.cs)
- One StableHash for the eight FNV-1a copies; values travel between games, so each site must stay bit-identical (ThrownThings.cs, SharedDice.cs, CoopAttackCheck.cs, CoopStateCheck.cs, CoopSave.RoomClocks.cs, PartsComponent.cs, EntityProcessor.cs)
- Flock flyers' RollAlike onto ThrownThings.Seed/Rolling instead of string.GetHashCode, D27 (EntityManager.cs)
- The two PathOf copies onto ScenePath (CoopSave.Rescue.cs, WishDrops.cs, ScenePath.cs)
- ModVersion.HasChinese onto ChineseLineBreaks.IsChinese (Util/ModVersion.cs, Ui/Util/ChineseLineBreaks.cs)
- HeroPartClips and HeroRoomFigure onto EventHooks.SpriteAnimatorPlay instead of their own hooks, D69; check first that the event is raised after orig (Hooks/EventHooks.cs, HeroPartClips.cs, HeroRoomFigure.cs)
- HeroCopies.Make with a prepare step, for the hand-written holders, D05 (HeroCopies.cs, ToolCopies.cs, HeroChildEffects.cs, HeroHarpoon.cs, HeroDust.cs, HeroRoomFigure.cs)
- One HeroCopies.Silence for "copies make no shake, rumble or noise", D07; the sites differ (destroy vs disable), and the harpoon needle gains it (HeroChildEffects.cs, HeroDust.cs, ToolCopies.cs, BindBurst.cs and about 15 one-off destroys)
- SkinManager's sheet names from SlashPictures.HeroSheets; check the skin fingerprint stays the same (Skin/SkinManager.cs, Skin/SlashSkin.cs)
- The Customizer active.txt names in one place (Skin/OwnSkin.cs, Skin/SkinMods.cs, Skin/AtlasSlashes.cs)
- big: D48 MemberHolds helper for plates, rings and poles, hatches, toll benches, cogs and grinders, about 6-7 commits (CoopSave.SpikedCogs.cs, PullRings.cs, WorldTriggers.cs, Trapdoors.cs, TollBenches.cs, PacedMachines.cs, CoopSave.cs)
- big: one SaidAgain helper for the seven hand-made sub-effect resends, D02, 2 commits plus a talk with the user about carrying them in PlayerUpdate (HeroHit.cs, HeroHarpoon.cs, HarpoonRingLook.cs, HeroChildParticles.cs, HeroDust.cs, HeroHidden.cs, HeroRoomFigure.cs)
- big: delete the Steam P2P transport nothing can choose, D57, one commit of about 1000 lines plus the register's D57 exception (Networking/Transport/SteamP2P/*, ClientManager.cs, ModServerManager.cs, SteamRelayLoopbackChannel.cs)
- big: delete the upstream save mirror (SaveManager, SaveUpdate, server save store, /copysave), 2-3 commits, waits on the SSMPServer question (Save/SaveManager.cs, SaveDataMapping.cs, ClientManager.cs, ServerManager.cs, ServerSaveData.cs, ModSaveFile.cs, CopySaveCommand.cs, UiManager.cs, EncodeUtil.cs)
- big: full synchronisation as the only mode, about 50 branches, 2-3 commits, waits on the SSMPServer question (ClientManager.cs, ServerManager.cs, ArenaCoop*.cs, BossRoomCoop*.cs, ServerInfo.cs, SSMPServer/ConsoleSettings.cs)

For the user:
- Keep the standalone console server SSMPServer, record it as an exception, or remove it
- Server admin command replies: translate them, or record them as English only
- Tack and pin copies when the thrower's game noted no placement: show nothing, or keep the copy's own roll as an exception

Rejected: 1 (merging the three one-line place formatters of the log, CoopHits.FormatPlace and the check classes' Where: too small to be worth it).

Register wording to look at (not changed in this run): D27 says RollByName has 6 users, and there are now about 12; D42 says arena bosses raise BossRoomCoop.BossFightStartedEvent, but ArenaCoop has its own events, which are wired to the same handlers; D43 could add that since 7ea3b10 the end of a memory arena is played live for a player who walks in; D57's exception names Steam P2P, which goes with the big item above.

Outcome: all 10 committed in SSMP (4c96c61, 2029274, dba83cf, b00a561, 63ca1e0, 53e18c2, fc3321c, ebe335e, 9bd1463, 4a1fa11), each built; 48 files, 197 lines in, 619 out; the game stayed closed. The review found nothing high or medium and four low things, all mended in 24d1e54: RemoveGoneReaders and SharedDialogue.StartTime that dba83cf left without a use; EnumValues<T> folded into EnumCache<T> (one place for an enum's facts); the compass line says nothing in chat while map icons are always shown; ProtocolCheck/FlowSurvey.md notes the end-hold and pairing are gone. INSTALL f207047 (two entries, 0.4.143), checklist t426 (hidden) and t427 (daily). Run: 9 agents, 66 minutes, 2.1 M subagent tokens.
Next run: since f207047.

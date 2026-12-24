# Code tidy log

## 2026-12-24 afternoon, 47ac51fd..e0175883 (the answers to the run's questions; tried that evening in two parts, see both "Tried"; three old things mended after, see "Mended")

What the user answered to the 16 items and the three of the fork's base, and what was built of it. USER 12-24 "其他先去改" for all but the three asked about; then "改吧" (the answer to one's own blow, its first half), "0.5，改吧，删吧" (one cap of half a second; the cage tells at once and both clocks go; the matchmaking server's source goes). Six engineers (Opus, high) built in work trees of their own, the main session built the cap, the cage and the deletion, and put the 22 commits together without a conflict.

Built (SSMP):
- 7af6756e one cap of half a second for what cannot be taken yet (D131, D147, D18)
- bbf9717e the cage that lets go is told at once, the clocks of 40 s and 30 s go (D190, new)
- 78287e1b, f225508c, 8ec7094c another player's dust, hit streak and spark through HeroCopies.Make; the clips of fliers, pellets and pins by ClipPlay; the rune and its bloom taken off in Quiet (D05, D02, D08)
- 942027d2, 6698ffeb, fd5cfe75 one age for a newcomer's words; a state run on by a time one way; one limit for every make-up (D149, D181)
- 30089c88, 77494dba, 403bef0b, bb824bd8 the search list from the dice's list; a health mark waits for the runner's step; a late tink on a creature's part sets nothing off; the word that a strike is through on every way out (D148, D109, D184, D183)
- 15d2520a, a628a26e, 3b47c9eb a fight called too early is kept; after a gap creatures are kept off by who runs them; two chat lines (D42, D97)
- c5b054e5, 19ebf7df the host's thread goes on past a message that throws; the direct connection's timing (D77, D97)
- da24d2ad, 444f8855, 7bec59f7, 5755d193 the addon API and the matchmaking server's source go (D189, new; D56, D173)
- 4012b50f a comment that gave a wall of 10-29 as the case of strikes that wait: the user said it was none ("那个是因为墙一直接不了，不是一个bug")
- c6dac34a the comments cite the user by the date and name no player: 736 paragraphs in 249 files by local/scripts/strip_quotes_1224.py, six more by hand; the quotes stay here, in the register. The count told to the user before (531 lines and 80 names) was too low: a fuller look found 1,284 comment lines with a citation, a quote or a name.
- e0175883 ten lines in installer/CHANGES.txt

One review, two readers (Opus, high), each finding checked in the code:
- The network: the handshake and the update packets of 0.5.36 and of this build read each other both ways, byte for byte, so each is turned away by the other with the words about the version. Found: the late ACKs that 19ebf7df times made one stall of 0.6 s a switch to the low send rate for 20 s and more; mended with the original author's own two mends of the congestion clock (4f0741df). The catch of c5b054e5 loses what waited in order behind the message that threw: said in its comment, no second catch (D77).
- Play: a kept challenge gave control back again at each change of what it waited for, also to a player who lay down or talked meanwhile; the two holds made the room's shape anew in every frame; the log of a walk said the capped time; the clip hook asked every animator whose it was (all in 14258ad2). Not so: the cage's state machine that sets the mark is the one with 'Uncatch' in all three rooms (the game's files); the storm's rune is a direct child on the hero and on the copy alike.
- Left, noted in the register: a strike on a creature handed on in the very blow may be told done twice (three players); a thrown thing whose creature is not known is kept off after a gap whoever threw it; below 50 frames a second a round makes up more slowly; the average round trip reads about a second for half a second after a stall on a direct link.

Not tried in a game that afternoon (see "Tried" below for the evening). No build after fa5be23d (r41) had run in one: the regression r42 was started on 14258ad2, both test copies sat at the game's own screen for choosing a language until they were closed (the settings of the copies were empty in this session, as at a first start; the values are in their key now), and the session stopped the run after 16 minutes as the computer was short of memory (1 GB free of 15.7 with both copies open). As a copy was told to quit a moment after the mod had started in it, the game crashed in its crash handler at the mod's Steam timer (SteamManager.OnCallbackTimerElapsed after "Shutting down Steam API"): seen once, not looked into.

To try, in two test games: regress.sh against r41; joins and late with drift.py and moves_apart.py (the newcomer's ages, the make-up below 50 frames); the health mark of a boss (marks.py, 4 of 3094 before); let_go.py, whose pattern for the word no longer fits the log; a fight called by one player while the other is out of the room (the hook, the turn to leave, a challenge; the roar, the lure, a start in the air, leaving the room); a gap of the link from both sides; a delivery wish read again; a tool thrown before the other comes in; dust and hits of a player with a skin; the runes of each silk skill with the shaman's crest (the blast of Rune Rage, the storm); a join over a direct connection and the line "Client says it runs"; a game of 0.5.36 against this build both ways; the Knight mark; the cage, by sending its state machine ZERO HP while it holds a player; a reconnect (603b4ccb). `^\[Error` and "Could not hook" in every log.

Tried 12-24, 16:14 to 17:08, in two test games on 14258ad2 (results r42d, r42e, r41b, kc, kc2, gap-lace), each part run in the foreground, as the session stops background runs while the computer is short of memory:
- The regression, all six parts: no `[Error` but BepInEx's own first line and no "Could not hook" in any log; both bosses level as in r41 (apart at a state's end: half 0.00, nine in ten 0.10 and 0.20; 0.08 to 0.11 s late); the young ones the same in both games each round. The computer ran slower than in the morning, so the old build (fa5be23d, r41b) was run under the same conditions: gulls and the three idle rooms alike (gulls: half 0.48 against 0.50, nine in ten 0.72 against 0.61). One room of the first run had its circling creatures 0.5 to 0.7 apart, in which the game's own loading took 5.0 s rather than 3.9: not there in the second run of the same build (r42e).
- A join over a direct connection: "Client says it runs: SSMP version v0.5.37" for both.
- A fight called by one player (`/1 19`, 'TRY EXIT' in the host's game alone): with both in the room it starts in every game; with the other gone to another room it is held back "until every player is in the room", stays so while the other is back in the scene but not at the fight, and starts in both games the moment they stand there.
- A link cut for 2 to 3.5 s some ten times in a boss fight: both games say it is held up and then no longer, nobody is taken for gone, the game that follows keeps the creatures off for 1.5 s each time and the one that runs the boss does not; half of the states still end 0.00 apart.
- Not come to by then (tried in the next paragraph): the cage (its creature is not out in the test save: 'Is Here?' of its 'Control' reads the save; the room greymoor_05 holds a boss as well, use another), a challenge spot (belltown_shrine, cradle_03, memory_ant_queen), a tool thrown before the other comes in, dust and hits with a skin, the runes, a delivery wish, the Knight mark, a reconnect after being taken for gone, 0.5.36 against this build, marks.py (wants its list of marks as first argument), let_go.py (no step was let go of in these fights).

Tried 12-24, 19:00 to 19:53, in two test games on 14258ad2 (results cage-1224, kept-1224, looks-1224, tools2-1224, markp, gull-0537ap, late-0537ap, v1-new-hosts-0536-joins, v2-0536-hosts-new-joins, k1-joiner-with-knight, k2-room-asks-knight), each part in the foreground:
- The cage (cage.sh; Bone_East_04c, with the jailer's part of the room switched on by hand in both games, as the test save has it off): the caught player's game says so and the other is held 0.09 s later. The creature sent ZERO HP 1.5 s after the catch lets go and tells it there and then: the other game let go 0.10 s later, both with a clear screen and no blocker left. Sent after the black screen, 8 s after the catch, the same in 0.07 s; the caught player's own screen stays black then, which is the game's own machine (its 'Uncatch' fades nothing back, and the creature cannot die there in play). The whole capture: both in the prison, in its clothes, 11 s after the catch. Seen there, and as it was before this tidy (the catch code changed in comments only): the game that follows plays the creature's states by itself, is "through the catch" at 'Start Caged Sequence' and makes the capture of its own player itself, 0.8 s before the caught player's game does; both end the same.
- A challenge at a spot (Cradle_03; the interact button by one player while the other is in another room): kept "until every player is in the room" with the one who made it free to move, kept on while the other stood at the door of the scene, and going on by itself as they were put into the room: the intro is told to the other game, which takes its player into it, and the boss is out in both. One "giving control back" for the whole wait.
- The hook (Bay_Cave_10 with the boss not met; 'HOOKED BOSS' told to the room's machine in one game, the line itself was not thrown): kept, and starting in every game as the other stood by. Not tried: the hook through the line itself, which sets the hero's hold through the roar.
- A reconnect: with the relay stopped both games counted a disconnect after 5 s and the joiner went back to its menu; "go back to the room" of the last room had it in the world again in 10 s (ready, the same save, the check), and the hook on the character's clips still has one handler (603b4ccb).
- Looks: another player's dust of a jump, a landing and a dash back and their hit streak are made in the other game, drawn from that player's own copies of the sheets ('Dust Effects (SSMP copy n)'). Tools: 20 kinds thrown (cogfly, two pins, barb, tacks, drill, flint, snare, two bombs, claw, ring, wheel, bola, harpoon pin, the three pellet guns, the line's lure, the lantern's wisps; the rosary cannon does not fire by the lab's throw): each came out as a copy in the other game and went as the thrower's did; cogflies thrown while the other was out of the room were there for them as they came in, in the same clip and place. Runes with the shaman's crest: the rune shows on the copies of Silk Spear, the thread storm, Rune Rage's cast and blasts and Pale Nails' blades, and no copy has a rune effect or a camera bloom (the caster's own have both). Nothing named for a rune was on the copies of Sharp Dart and of Cross Stitch's stance (no blow was given for it to parry).
- A health mark (77494dba): Lace's second fight with one game's two marks set to 99999. That game ran the boss at both marks and hopped at once (health 743 and 703 of 800), and the other, whose own marks said no, took the same way "as in" that game; marks.py pairs 63 checks, none went otherwise. Its list of marks is made anew as results/allcontrol.txt (FsmScan --params "CompareHP" --fields "." --states 1 --fsm ".").
- The stun at one's own blow (gull.sh, 4 times): the gull leaves in both games each time, no step let go of. let_go.py reads the second wording too now ("which it answered here already another way").
- One who comes in later (late.sh, three rooms, twice each): no creature more than 0.5 apart and all within 0.2 after half the stay (12-23, the same rooms: 0.9 and 1.7).
- 0.5.36 as released (0823cfb9) against this build, both ways (cross.sh: one copy loads its plugins from a second BepInEx folder, by Doorstop's command line): the host says "Client runs mod version ..., this host runs ..., rejected connection" and the joiner reads the words about the version with both numbers, each way.
- The Knight mark (a stand-in plugin with the ID of KnightInSilksong, local/scripts/KnightMark): a joiner with it is logged as "SSMP version v0.5.37, KnightInSilksong v1.2.3" and comes in; a host with it whose room asks for it turns away one without, who reads the words of KnightMod.
- Every log: no `[Error` of the mod in play and no "Could not hook". Old things seen, each in 0.5.36 too: the host's "[ChunkSender] Fatal error in SSMP Chunk Sender background thread: The collection has been disposed" at every join it turns away; the joiner's "[NetClient] Client is not connected to a server, but received data, ignoring" once after being turned away (the fork's own line); 165 lines "Error Loading Action ... Fsm not initialized" of PlayMaker in Player.log at the first world a game loads (4,223 in the real game's log of 12-22, the same states), whose reader is not found.
- Not come to: a delivery wish read again (its new line follows the code by reading alone); the hook through the line itself; the harpoon's spark at a wall; a skin with art for the dust (no skin installed has any for that sheet, and the two copies share one skin folder); a make-up below 50 frames a second apart from the slow afternoon; three players.

Mended 12-24, 20:20 to 22:20, the three old things that the tests above had turned up (SSMP c13edd06; the user's "都改了？"), each tried in two test games on that build (results fix3-cage-final, fix3-barnacle-old, fix3-barnacle-new, r43-*, k2b-refused-then-taken):
- The error of the sender at a join that the host turns away: the fork's own code (the host disconnects the client it refused from the sender's own thread, once the refusal is sent, which disposes of what that thread takes its next packet from). The thread now looks whether it was stopped after it told that all is sent. A host that turned a joiner away logs no error, and takes the same joiner once the room no longer asks for what they lacked.
- The lines "get_actions: Fsm not initialized" and "Error Loading Action" in Player.log: the mod's own, the third reader of its kind (after 39e453c of 10-03 and e298329 of 11-29): `CoopSave.OwnCreatures.StatesOf` (a6c17508, 11-29) read the states of a template for every state machine of a room that has one, and a template that the game has built nothing from yet has states without a state machine: an error at every reading, and broken actions at the first (2,444 and 165 lines as a test game came into its first room). The game's own copy of a template gives each state the template's state machine first; `FsmReader.ReadableFsmOf` does the same, and every reader of a template goes through it (four). Player.log after: none of either, and no exception, in every session of the evening.
- The capture by the cage's creature in the game of the player it did not catch: two rules that each held alone. The move of a catch ends where the state machine rests, which a state with no way out counts as; what the creature does to the player it caught is kept off the other players through the move. So the last state of this catch, which makes the capture, ran for the uncaught player by that game's own call. The same took a mask off the uncaught player as a barnacle killed the player it held (9 to 8 on 14258ad2, 9 to 9 after). Such states are now kept off with the catch (D191). The tidy read both rules against the code and found each kept: it was the run of the cage, which no test game had made before this evening, that showed the two meeting.
- The regression (regress.sh, its six parts one by one) is alike to r42d and r42e: gulls after a join half 0.48 apart (0.50), the two boss fights 0.00 apart at the end by half and 0.10 to 0.14 by nine in ten, with the follower 0.10 s behind (0.11). The whole capture by the cage: the uncaught player is taken 0.10 s after the word of the caught player's game, both in the prison; let go 1.5 s after the catch: 0.10 s.
- One review (Opus, high) of the three: nothing that the game's own creatures reach; as it said, the keep-out now ends as a state machine goes on from such a state, whatever takes it on and wherever to, so that a catch that began anew from there would be kept and followed anew. Left as they were: what is kept off is dropped without being let back in as a session ends; a state with no way out that two catches lead into from states of their own is of neither.
- Register: D191 new; D182 and D190 changed.
- Not tried: the other creatures of D191 that were found by reading; three players.

Still open from the run above: its four later and four big items; the four lab settings of the matchmaking client, which thread through the original author's code as parameters. D106's and D186's wording.

Register: D189 and D190 new; D02, D05, D08, D18, D42, D56, D77, D97, D109, D131, D147, D148, D149, D173, D181, D182, D183, D184 as these commits changed them. The workflow no longer names SSMP/Api and MMS/, and tells its engineers that comments, docs and commit messages quote none of the user's words and name no player.

Next run: since c13edd06.

## 2026-12-24, 8185ce64..fa5be23d

USER 12-24 "来整理这份屎山代码……拿不准的先问我，先问我！": nothing that changes play goes in before the user says so, so every item that would change what players see is a question this time. Fifth run of the workflow (register D01-D188). Four readers sent 41 findings. Merged, these come to 38 items (one from a reader's notes): 9 picked (all quiet), 4 later, 4 big, 16 for the user, 2 exceptions written into the register (D09, D59), 3 rejected.

Picked:
- T1 Delete the fork's dead branches of AnimationManager: the ProcessEvents handler and its hook, the empty controller-clip list, the down-dash latch, the debug flag
- T2 What a newcomer is told runs each part through PartSteps.Run, and TellHowRoomStands loses the cameIn it no longer reads (D77, D182)
- T3 BenchCoop leaves struck things out of the save through CoopSave.LeaveOutOfSave (D186)
- T4 FlowSurvey.md says which of its flows are gone and where each lives now
- T5 The main-thread queue runs each queued action on its own, so one that throws no longer drops the rest of the frame's (D77)
- T6 The client's connect and disconnect run each of their parts on its own (D77)
- T7 Delete network code that nothing sends or registers: the client's team in its setting update, the addon connection-packet handlers, ServerSettings.GetCopy
- T8 The heartbeat listeners, the boss rooms' update steps and the harpoon and HUD watches tell their errors through PartSteps.Tell (D77, D182)
- T9 UpdateManager takes a transport in one place, without the packet-size fallback that no transport reaches (D57, D77)

Left for later:
- The send loop's eight catches onto PartSteps: the timeout part breaks out of the loop and HeldAfterRenewal and RenewLink give a value from their catch, so the tick does not split into RunOver parts as it stands, D77/D182 (Networking/UpdateManager.cs)
- No list and closure per packet on the receive and relay paths: InMadeOrder's OrderBy is stable and List.Sort is not, so equal orders must keep their arrival order; weigh the relay's per-target copy with it, D69 (Networking/Packet/PacketManager.cs, Game/Server/ServerManager.cs)
- The pause menu onto the backpack's _keepTimeRunning; needs the game's own pause call checked, which a read of the mod alone cannot do, D68 (Game/Client/PauseManager.cs, ClientManager.cs)
- FrameWatch's and LoadWatch's stop-after-one-throw flags onto PartSteps.Tell: FrameWatch's flag also turns Focused off, which SteamManager reads, and LoadWatch's also stands for a hook that could not be made, so each needs splitting first, D77 (Util/FrameWatch.cs, Util/LoadWatch.cs)
- big: a handover word waits in the creature's line, not in _handedBeforeTold; not shown quiet, as the line's half-second let-go may move a handover by a frame; 1 commit and a check in the test games, D182/D168 (Save/CoopSave.OwnRunners.cs, Save/CoopSave.cs)
- big: what a boss room's wait gave back is put back by the game's control count and the interaction, as HeroHold reads it, in place of the RegainControl and EnableInteraction mends; 1 to 2 commits and the harpoon and talk cases tried again, D42 (BossRoomCoop.Wait.cs, BossRoomCoop.Dialogue.cs, HeroHold.cs)
- big: one store for words that came before the client could take them, handed on in made order once the handlers are in; 1 commit and joins tried over an uneven link, D140 (Networking/Client/NetClient.cs, Networking/Packet/PacketHandlerRegistry.cs, ClientManager.cs)
- big: a rest's reset sent as a co-op save word in made order, with no second main-thread hop; 1 commit across server and client and a rest tried with two players, D140/D186 (Packet/Update/ServerUpdatePacketId.cs, Game/Server/ServerManager.cs, Networking/Client/ClientUpdateManager.cs, Networking/Server/ServerUpdateManager.cs, BenchCoop.cs)

For the user:
- After a reconnect every one-shot move is sent twice, as AnimationManager never takes off its animator hooks and the lava bell's listener (D182)
- A teammate's dust, hit streak and harpoon spark made through HeroCopies.Make, so their skin dresses them (D05, D182)
- What a teammate's copy is stripped of (the shaman rune, the shakes and flashes of its machines, parts that go by the local hero's facing) done in one place for every copy (D04, D08)
- The copies of fliers, pellets and pins play their clip by ClipPlay (D02)
- A boss's health mark checked by CompareHP waits for the runner's step as one read by GetHP does, or neither waits (D109)
- The search list of rolling actions built from SharedDice's list (D148)
- One way to run a state on by a time and one limit to what a creature makes up per frame, the hover's make-up through Shift (D181)
- No travel time in what a newcomer is told of a hovering or walking creature (D149, USER 12-07)
- One cap for a strike that its thing cannot take yet: 1 s or 0.5 s (D131, D168)
- A blow that the other game never answers: always answered, and on expiry no step back to before the blow (D174, D183)
- A late strike on a creature that nothing reaches here sets none of its parts off (D184)
- The prison catch's 30 s and 40 s clocks, replaced by telling the others as the cage lets go (D14, D77)
- Two Chinese lines that say 同步; the delivery one may promise what the code does not do (D63, D110)
- A fight that a player's own act starts too early: kept for when all are there, or refused, for all of them alike (D42)
- After a link gap, keep off the hurt of the creatures that another game runs, on every game, in place of by the scene-host role (D97, D174)
- The friend's name in about 80 code comments of 31 files

Rejected: 3 (the idle-boss log on TargetTurns' MoveAt, which NoteMove notes by other filters; CoopSave.Check's read flag, which is no caught error; one constant for the 1200 bytes of the four UDP and hole-punch transports, cosmetic under D57's exception).

After the run (main session, SSMP ..47ac51fd, pushed): the review found nothing high or medium and two low, both mended (d655c514: the team out of the client's setting update in its write and read too; f08acfbc: the [Harpoon] tag back in the watch's error line). The first of the user's items was built without asking, as a hook left on is a plain fault (603b4ccb). The workflow takes `visible: "ask"` and `trailer` now, and its readers look for mends that pull against each other (point 5).

The code that came with the fork, read by one more reader (USER 12-24 "这个项目一开始是fork的别人的，我也不知道底子怎么样"): 44,700 of the original author's 68,480 lines are left, a fifth of the 224,959 now. What play stands on was rebuilt where it was weak (UpdateManager alone took 29 commits); what was never touched is mostly what the two players never run (direct connection and hole punch, the lobby list, the addon API). Done: the RttTracker times no send on the relay (6570b636), the checkbox component and eleven images out (ea65c7c1). Not done: the four matchmaking settings that nothing sets, as they run as parameters through the matchmaking code that is still the original author's line for line. For the user, with these: one catch per message on the server's processing thread; the original author's three mends of the direct connection's reliability (eb985a81, 2aff6baa, 9372960c) and the send rate put back at Reset (f0cae1f8); whether the addon API stays (about 4,000 lines, no addon); whether the MMS source stays (3,400 lines, the same as the original author's newest). Left out, not checked or turned down before: the unknown-client line (steam-relay-transport.md), server state from two threads at a timeout, the last packet sent on the caller's thread.

Also for the user: the comments of the code quote the user in 531 lines of 170 files, beside the 80 with the friend's name.

Register wording to look at (not changed in this run): D106's Now still names CoopSave.BreakingCreatures, CoopSaveUpdateKind.BreakingCreature and CountsAsAKill, all gone (the lanterns go by StruckThings, D186); D186's "one table of kinds" sits beside a second table it names itself.

## 2026-12-23, 86bbdfd7..fa5be23d (all the fights of the debug trips, and what stands for one who comes in)

USER 12-23 "话说之前不是做了调试模式，可以传送所有首领战和遭遇战，都做了你大可以写脚本都过一遍（比如让首领慢慢掉血，这样还能看看转阶段会不会有问题", "遭遇战可以一个一个死看看转阶段和死亡", and "还有会掉东西的为啥是完好的，会掉丝的丝轴？其实我们是同步的，所以规则应该是同步的东西都要看到的就是那个样子". `local/scripts/ReplayLab/fights.sh` takes two test games over an uneven link to each of the 49 fights of `/1` and the 66 of `/2`, both heroes striking: a boss loses its health over 75 s, the creatures of an encounter die one after another; both logs, a recording of 10 a second and how the room stands after it are read by `look.sh`. 60 commits in the worktree `merge-more`, part of 0.5.37.

What went apart in the fights, found and mended:
- What a boss throws and tells to go (781133f6, 7cafe5fb, 28f39d20: D152, D174); the end of a state taken for its way in a stall; one game's clock sent as a time (c88b34c5: D188); a state put a frame late, its clip through at once (D111); the health that a creature is given anew as its object goes (e362c115); the body of a boss turned otherwise as it dies (6f95ffac: D117); a blow in which the game's own code throws (fb9f0182: D183).
- A boss handed over in the middle of a fight was taken for one that fights nobody, and turned to whoever struck it, six times in 1.5 s (6f95ffac).
- Two dancers began 3 s apart (8c05e8cf: D42), and their room was read anew every second for the whole fight (f63093b1).
- The game closed without a word where a player who was just put back from a fall touched what hurts again within half a second: a copy that made copies of itself (bdfe0110). What logs such an overflow instead had not found its place since game 1.1 (f38971ea).
- What walks to and fro or hovers by the game's own code was told by nobody (cbd1313a, 7882e6e6: D181, D187), and one that rests on its way made up its way and rested as much sooner for it (08a5218c).
- Automatons that turn themselves over at a wall walked the other way after one turn more in one game, and a creature that tries every frame to come out of the water told four steps a frame for it, which held up all else by 1.5 s (1f8d6fc6: D181, D148).
- An automaton that stops after a count of its steps, and flies that bounce about, were never put right, as the one counted as in a fight and the round of the others was one state too long to be seen as one (0035e859: D181).
- Whom a creature goes after was chosen as it began to aim, just after that step had been told: the two games aimed at another player each, all through the wind-up and what came of it (56c00ba7: D174). Counted over all the logs of the day, a creature turned within 20 ms of a step that it had told 895 times, most of them at a wound, where every game does the same.
- The music before two fights went on under them for the player who had not woken them; the ball of a dead bomber threw as it was struck; the caged gulls of a room were others in each game (f3361113: D161, D183, D171).
- The tense music before any fight went on under it for one who came to where it plays only after it had begun (bc1187c8: D161).
- A way that the mod moved a creature by its body alone was undone by what jitters by its object, and an automaton's ray, cast from where the object still was, hit its own body, so that it turned round as at a wall (a321739f: D181); a fly chose the nearest place to work at by where it was in each game (D174).
- A move that a boss picks at random, which each game takes by itself, began as far off as the boss was, 177 times by 2 and more in 130 fights: after a stun in the air a hunter leapt, dived and called its spikes 4.7 from where it did in the other game (b4045723: D181).
- The point that a boss picks to come out at went with no word where it had picked several times in a frame: it came out elsewhere in 25 of 140 leaps, up to 24 away (608cc33b: D148). I had read it as 0.1 s of a very fast boss until its places were compared leap by leap; the nine other bosses that vanish and come out again do so at the same places in both games, 190 times of 191.
- The head of the boss of `/1 41` told 4000 steps a second for up to 6 s while it found no place to come out, 100 tries in every frame, which took that game from 38 to 28 frames a second (93165e02: D148). Only a last run of that fight had its tail in the middle for long; `toldrate.py` counts the steps told a second over all fights: no other creature went on so for longer than a frame (see the last boss below).
- A boss that picked its next move at 352 health in one game and at 349 in the other, with the 350 of its second part between, as the blow was yet to be taken off in the one: it whirled there and roared here, each for itself for 2.5 s, as the step of the picked move was taken for one gone past (`/1 25`, d419410a: D142). Of some 70 steps let go of so in all the runs two came out of a pick; every other was made up for by the next step. Counted then over all the recordings, 4 of 3094 checks of a health mark went otherwise in the two games; how the game that runs the creature went was here already each time, and is taken now (bac06a49: D109). Tried with the mark raised to 5000 in one game alone (`sweep42a`, `sweep42b`; `/1 25`, `/1 29`, `/1 23`, `/1 4`): where the told step was here, that game took it in the same millisecond and began no second part of its own; where it came to the check up to 0.05 s before the other game did, it began one and was put into the told move after 0.007 to 0.13 s; the second part came for both together.
- The last boss, where no place to come out at fitted, told all 100 tries of a frame, 80 kB, more than a packet holds, which was dropped with every other word in it, five times in one fight (`/1 29`, d49ce207: D148). No place fitted in 2 of 7 runs of that fight, the second on the mended build, silently; seen by the errors in the log alone; `loudrounds.py` lists every machine that told a round again and again within a frame over all the recordings (that boss 200, the boss of `/1 21` 100, the others under 20), and `retryloops.py` found by the actions of all machines which others could.
- What a second state machine gave a creature while the first held it still at a check was lost: a bat whose wings had it go up went on down, up to 10 away until its next move (c8f43112: D109).
- A boss stunned by a blow that came late, just after it had gone into the lava, fought on unseen and struck by nothing, and fell out of the room; the white stag, struck as it was to cast, was gone for 1.1 s for the one who had struck it, 18 times in 7 runs of its fight (06fe75fe: D183, D109). Found by the boss of `/1 18`, seen at 246 below its room, and then by a new reader, `flags.py`: it goes through the steps in both logs and keeps what each of them switches of a creature (drawn, its collider, its layer, whether a blow wounds it), and says where the two games had it otherwise. `stunhid.py` with the same: of 685 stuns of all runs the one in the lava alone came while its boss was out of reach.
- What the boss of `/1 18` calls came out 2 s late for the player whose game does not run it, 10 times of 10, and once not at all (0b9cc874: D159): it lies in wait for players as well as for the summoner, so it waited for the step of the other game, and the word of that step waited for the summoner here. Seen by nobody in seven runs of that fight, as the middle and the nine in ten of how late a fight's steps come said nothing of it; `latesteps.py` lists the steps that come late in one game each time, and over all the fights that was the only one.
- A creature that blows keep from its next move was never put level: the guard with the big shield charges on through every blow on it, and was up to 22 away from where it was in the other game (`/2 35`), and the bats of `/2 47`, struck by both heroes, stood 3 to 5 apart at half of the blows (e4fb6f6e: D181). Found by `onegame.py` (what one game did and the other did not) and `endsapart.py` (which states end far apart, over all the fights): the shares of the time that a whole fight is apart had not shown it. The first try (14a246d5, e2925234) compared the steps back into the flight, like those of a round, and did nothing for the bats: the steps that a blow of the other player sets off are taken as they come and were not looked at there, and those after a blow of one's own tell of the place before the knockback. That it was only where the creature gathers speed was seen in the closing round: a pilgrim and a roller that walk at an even speed were 3 behind under the blows of both (`/1 3`, `/1 15`), and are 1.5 and 0.7 at the most since every state counts in which one moves by itself (30503301).
- A creature that makes no move at a player, like the small crabs of `/1 8`, was put right by nothing for as long as it was struck, and by nothing ever once it had fallen from its ledge in one game alone (69685e6c, aa222c25: D181). `levels.py` (who stood on another ground in the two games for 2 s and more) found no other of it in 160 recordings.
- The boss that waits for a player to turn to leave came down for both as one did, but its room, the roar and the breaking floor, went on for that one alone (e6e12491: D161). No other boss scene has such a second step that one player takes. Found only as the script told one game instead of both: `talk=` and `into=` tell both.
- The cellar of `/2 39`, whose fight a player starts by reaching for what lies on a table, had started by the script alone until then: started as in the game, its table, its two broken walls and its shut way out were there for the one who reached alone (9f6329cb: D161), and one who came in during the fight found them whole (6af086d8). The other starts by one player are played for both already, tried from either side: the pull ring (`/2 18`), the floor that is struck open (`/2 37`), the gong (`/2 32`), the inspect places of the bay (`/2 56`, `57`), the taunt and the needolin.
- One who stayed outside while the other fought and walked in once it was won was shut in for good in the mess hall of a ship (`/2 65`), whose machine shuts the gates before it starts the battle, in the library (`/2 16`), whose doors have a closer of their own, and in `/2 3`: nothing shuts the gates of a won encounter any more (81159858, 848deae5: D43). Found as `keepout` kept one of the two out of all the encounters that a player walks into; both had always stood in them together until then.
- A bat near the ground flapped down as the one in the other game flapped up, hung in the air for up to 0.5 s after a blow, and called twice for each time (`/2 47`, b0efb026: D109).
- A creature that one player had just killed took up what the other game had it do before that blow, and died once more (3 times in all the fights, `/1 20`, `/1 36`, `/2 53`; 56340018: D109; `letgo.py`).
- On a debug trip one alone took the clothes back, and the last creature of that encounter never came (53091cd9).

Where the creatures of a room are for one who comes in (7882e6e6, 4fdbf422, b59b44c1, 1f8d6fc6, 0035e859: D187): two still players, the second in and out again and again in twelve rooms (`late.sh`), and one who leaves two boss fights in the middle and comes back (`midfight.sh`).

What stands for one who comes in, whatever it gives (9ebb38a1, e9e7c3f6, 6f95ffac, c293e74f, 440c57b8: D186): one of two games struck everything of 39 rooms and the other came in after (`wreck.sh`), and in 11 rooms what is each player's own was looked at once more alone, and all of it after a rest (`share.sh`).

Review: three opus-high agents, read only, one round: 13 findings, 12 right and mended in 64adec30, 4fdbf422 and f63093b1, one refuted (a cage shown broken keeps no item: its parts come on with it). The worst: the blows of others on a string not broken yet went into the save of one who had only walked by; what a rest had brought back was saved as broken again; and what walks and rests by its own clock went backwards for one who comes in (new with 7882e6e6).

The closing round, on the last builds: each of the 115 fights was gone through at least twice, up to 15 times, 549 times in all in 22 hours, 80 of them (52 fights) from 93165e02 on. Every one was won alike in both games, none of the mod's own errors in any log, no packet too big. Read over all of them once more by the readers: a step of the game that runs a creature is there 0.09 to 0.12 s later in the other in the middle and 0.12 to 0.35 s in nine of ten; 434 of 436 checks of a health mark went the same way, the two others were taken over.

Three spars that a talk leads to and no debug trip, tried too (`go=<scene>/<gate>` in `fights.sh`, `stand` to keep both in reach of the talk): the one of the peak and the one of the map seller ran to their end alike, and so did the one of the library, once both heroes were kept in its range. On the first try the blows of the one whom the knight went after had pushed them 1.3 out of it, and the spar was called off for both, with the other still in it (`Check Spar Unalert` asks about whom he goes after). Both say yes at their own box, and it starts within 0.1 s in both.

The regression (`r40`, on d49ce207) stood as the one before it or better: ten walk-ins on the gulls nine in ten 0.61, `Lace Boss` nine in ten 0.60 and at most 3.6 (10.1 before), the whale 0.3 at most, the three idle rooms alike (up to 3.0 for some seconds after the stall that the test makes), but for one crawler that fell off its ledge onto spikes for the one who had come in, up to 21 from where it was for the other, for 8 s: put at the end of its ground it had turned round at once, and was turned back (fa5be23d: D187). Of 5799 creatures that one who came in found in all the kept runs that befell this one alone. Tried again with crawlers that see the end of their ground from 6 off (`crawlsee`, `run_crawl.sh`): on the build before, 5 of 32 were turned back and 3 of them fell onto the spikes; on this one none of 72 was, each going the way it faced in every frame. Three fell all the same, over a gap that a ray from 6 off looks across to the next ledge, which is the trial's doing.

Left, seen and not changed:
- A boss that a blow stuns in the air or in a fast swoop falls in each game from where it was there, up to 8 apart until its next move, which starts at one place (b4045723). A blow is answered where the creature is, at once.
- While nothing comes of the game that runs a creature the other goes on by its own pick, and comes out elsewhere where that is a point to vanish to: 1 of 46 leaps with the link held up on purpose (OwnAlone, D174).
- Two heroes who strike a boss from both sides push it to and fro, each game by its own blows first: a dash that a blow stopped as it began in one game went 10 far in the other, where the blow came 0.1 s into it, level again 0.3 s later (`/1 6`).
- An automaton caught on a seam of the floor in one game walks on in the other, up to 6 apart for some seconds; it is level again at the next turn.
- Where a beaten boss lies at the end is each game's own (`/2 62`: once one of them fell into the water), as the endings are.
- What hovers about its place at random goes by the same dice in every game, but rolls once more as it comes to the bound of its range: where one just touched that and the other just did not (0.02 apart), their ways part for good, up to twice the range, until someone comes near: 2 of 4 swimmers with a range of 1 in `/2 10`, after 16 s, none of 11 flies of ordinary rooms in 664 s. To mend: the game that runs it tells how it flies at such a turn (`TellHovers`, with its place), and another whose own is elsewhere takes that, its home moved along by what they are apart, which then goes to nothing.
- Flyers under a low ceiling tell a step of their steering up to 40 times a second: load, nothing that is seen.
- A creature that comes out only near the player it goes after, like the handmaidens of `/2 25`, stays hidden for as long as that player stands outside the shut gates of its encounter; it came out as they walked in (`sweep30b`). Whom the creatures of an encounter go after does not ask who is inside it.
- A charge that a blow cuts short in one game goes on in the other until the blow comes there (`/1 26`), as in the game a blow does.
- Three tufts of grass, the lily pads, the smallest dragonflies and the gulls of the background are each game's own.
- The spar of the library is over for both as soon as the one whom the knight goes after steps out of its range at one of his picks, wherever the other stands.
- Not to be tried to its end by a script: the boss without health (`/1 17`). In `/2 63` and `/2 64` pirates come for ever once the battle is won, in both games.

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
